using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Pnukee.ERP.Core.BackEnd.Seguranca;
using Pnukee.ERP.Core.Logs;
using ILogger = Serilog.ILogger;

namespace Pnukee.ERP.API.Security
{
    public class EndPointTokenAutenticador : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly ILogger _PrivLog;


        public TokenParser TokenParser { get; }

        protected override Task HandleChallengeAsync(AuthenticationProperties properties) => Task.FromResult(Response.Headers["WWW-Authenticate"] = "Token");

        public EndPointTokenAutenticador(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ISystemClock clock, TokenParser TokenParser) : base(options, new FakeLoggerFactory(logger), encoder, clock)
        {
            _PrivLog = new LoggerManager(Serilog.Log.Logger, string.Empty).CriarLogger("Autenticador");
            this.TokenParser = TokenParser;
            TokenParser.Assign(this);

        }

        public class FakeLoggerFactory : ILoggerFactory
        {
            private readonly ILoggerFactory _LoggerFactory;

            public FakeLoggerFactory(ILoggerFactory LoggerFactory)
            {
                _LoggerFactory = LoggerFactory;
            }

            #region Implementation of IDisposable

            public void Dispose()
            {
                _LoggerFactory.Dispose();
            }

            #endregion

            #region Implementation of ILoggerFactory



            public void AddProvider(ILoggerProvider provider)
            {
                throw new NotSupportedException();
            }

            Microsoft.Extensions.Logging.ILogger ILoggerFactory.CreateLogger(string categoryName)
            {
                return _LoggerFactory.CreateLogger("Microsoft.Autenticador");
            }

            #endregion
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (Context.Request.Method.Equals("OPTIONS"))
            {
                return await Task.FromResult(AuthenticateResult.NoResult());
            }


            var endpoint = Context.GetEndpoint();
            if (endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null)
            {
                return await Task.FromResult(AuthenticateResult.NoResult());
            }


            try
            {
                if (IgnorarContexto())
                {
                    return AuthenticateResult.NoResult();
                }

                if (!Request.Headers.ContainsKey("Authorization"))
                {
                    return AuthenticateResult.Fail(this.ResponseError("Token de autorização não especificado"));
                }

                var AuthHeader = AuthenticationHeaderValue.Parse(Request.Headers["Authorization"]);
                if (AuthHeader.Scheme.ToLowerInvariant() != "token" && !string.IsNullOrEmpty(AuthHeader.Parameter))
                {
                    _PrivLog.Error("Schema de autenticação não é token");
                    return AuthenticateResult.Fail(this.ResponseError("Apenas o schema de Token é suportado"));
                }

                var Token = string.IsNullOrEmpty(AuthHeader.Parameter) ? AuthHeader.Scheme : AuthHeader.Parameter;
                if (string.IsNullOrEmpty(Token))
                {
                    return AuthenticateResult.Fail(this.ResponseError("Token não especificado"));
                }

                if (!ValidarToken(Token))
                {
                    _PrivLog.Debug("Token Inválido: " + Token);
                    return AuthenticateResult.Fail(this.ResponseError("Token Inválido"));
                }
            } catch (Exception e)
            {
                _PrivLog.Error(e, "Erro ocorrido no processo de autenticação");
                this.ResponseError(e.Message);
                return AuthenticateResult.Fail(e.Message);
            }

            return AuthenticateResult.Success(this.SetClaim());
        }

        private AuthenticationTicket SetClaim()
        {



            var SessaoProvider = TokenParser as ISessaoProvider;

            var ClaimsList = new List<Claim> { new(ClaimTypes.Name, "Operador") };

            if (SessaoProvider is not null)
            {
                var Sessao = SessaoProvider.ObterSessao();
                ClaimsList.AddRange(Sessao.Permissoes.Select(Permissao => new Claim("permissao", Permissao)));

                ClaimsList.Add(new Claim("OperadorID", Sessao.Operador.RegistroID.ToString()));
                ClaimsList.Add(new Claim("Operador", Sessao.Operador.Nome));

                if (Sessao.Cliente is not null)
                {
                    ClaimsList.Add(new Claim("ClienteID", Sessao.Cliente.RegistroID.ToString()));
                    ClaimsList.Add(new Claim("Cliente", Sessao.Cliente.Nome));
                }

                ClaimsList.Add(new Claim(ClaimTypes.Name, "Operador"));

                _PrivLog.AddVar("Operador", Sessao.Operador.ToString())
                    .AddVar("Token", Sessao.Token)
                    .AddVar("ClienteID", Sessao.Cliente?.ToString())
                    .Information("Token Autenticado {Operador}", Sessao.Operador.ToString());
            }

            var Claims = ClaimsList.ToArray();
            var Identity = new ClaimsIdentity(Claims, Scheme.Name);
            var Principal = new ClaimsPrincipal(Identity);
            var Ticket = new AuthenticationTicket(Principal, Scheme.Name);



            return Ticket;
        }

        protected bool ValidarToken(string Token)
        {
            return this.TokenParser.AplicarValidacaoDoToken(Token);
        }

        private string ResponseError(string Erro)
        {
            if (Context.Request.Path.ToString().ToLowerInvariant().StartsWith("/swagger/") ||
                Context.Request.Path.ToString().ToLowerInvariant().StartsWith("/docs"))
            {
                return Erro;
            }

            Context.Response.ContentType = "application/json";
            Context.Response.StatusCode = 401;

            var ObjErro = new
            {
                sucesso = false,
                erro = new
                {
                    error = Erro,
                    traceId = Guid.Empty.ToString(),
                    innerEx = false,
                    uiMessage = (string)null
                },
                status = 401
            };

            var ToWrite = JsonConvert.SerializeObject(ObjErro);

            using var writer = new Utf8JsonWriter(Context.Response.BodyWriter);

            writer.WriteRawValue(ToWrite, true);

            return Erro;
        }

        private bool IgnorarContexto()
        {
            if (this.Context.Request.Path.ToString().StartsWith("/assets", StringComparison.OrdinalIgnoreCase) ||
                this.Context.Request.Path.ToString().StartsWith("/docs", StringComparison.OrdinalIgnoreCase) ||
                this.Context.Request.Path.ToString().StartsWith("/ping", StringComparison.OrdinalIgnoreCase))

            {
                return true;
            }

            return false;
        }


    }
}