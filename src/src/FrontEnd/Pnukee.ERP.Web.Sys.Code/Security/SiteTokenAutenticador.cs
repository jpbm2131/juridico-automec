using Microsoft.AspNetCore.Http;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Serilog;

namespace Pnukee.ERP.Web.Sys.Code.Security;

public class SiteTokenAutenticador : IAutenticador
{


    public HttpContext Context { get; private set; }
    public Sistema.Sistema Sistema { get; }
    public bool Autenticado { get; private set; }

    public SiteTokenAutenticador(Sistema.Sistema Sistema)
    {
        this.Sistema = Sistema;
        this.Log = Sistema.CriarLogger("SiteTokenAutenticador");
    }

    public ILogger Log { get; set; }

    public ISessao Autenticar(bool AutoRedirect)
    {
        Log.Verbose("Iniciando processo de autenticação");

        var AlternateAlthValue = string.Empty;

        if (this.Context.Request.Query.Any(x => x.Key.Equals(ERPPageAuth.SESSAO_COOKIE_NAME)))
        {
            Log.Information("Query contem dados de autenticação");
            AlternateAlthValue = this.Context.Request.Query.FirstOrDefault(x => x.Key.Equals(ERPPageAuth.SESSAO_COOKIE_NAME, StringComparison.OrdinalIgnoreCase)).Value;
        }

        if (this.Context.Request.Headers.Any(x => x.Key.Equals(ERPPageAuth.SESSAO_COOKIE_NAME)))
        {
            Log.Information("Header contem dados de autenticação");
            AlternateAlthValue = this.Context.Request.Headers.FirstOrDefault(x => x.Key.Equals(ERPPageAuth.SESSAO_COOKIE_NAME, StringComparison.OrdinalIgnoreCase)).Value;
        }

        var SessaoCookie = this.Context.Request.Cookies.FirstOrDefault(x => x.Key.Equals(ERPPageAuth.SESSAO_COOKIE_NAME));

        if (SessaoCookie.Equals(default(KeyValuePair<string, string>)) && AlternateAlthValue.IsNullOrEmpty())
        {
            this.DeletarCookie();
            var Ctx = (DefaultHttpContext)this.Context;

            Log.Error("Cookie de Sessao ausente ou inválido");

            if (AutoRedirect)
            {
                this.Context.Response.Redirect("/auth/login", false);
            }

            return null;
        }

        var Token = SessaoCookie.Value;
        if (Token.IsNullOrEmpty()) Token = AlternateAlthValue;

        var RetSessao = this.Sistema.Services.Auth.ObterSessaoPeloToken(Token);
        if (!RetSessao)
        {
            Log.ToDebug(RetSessao.Exception, $"Não foi possível obter dados da sessão pelo cookie", new LogProp("Token", "Token"));
            this.DeletarCookie();
            if (AutoRedirect)
            {
                this.Context.Response.Redirect("/auth/login", false);
            }

            return null;
        }

        this.Sistema.Services.Auth.PingSessao(RetSessao.Retorno);
        this.SetCookies(RetSessao.Retorno);

        Log.Verbose("Token autenticado. Sessão Criada");
        return RetSessao.Retorno;
    }

    private void DeletarCookie()
    {
        if (Context.Response.HasStarted) return;
        Context.Response.Cookies.Delete("Sessao");
    }

    private void SetCookies(ISessao Sessao)
    {
        if (Context.Response.HasStarted) return;

        var CkOptions = new CookieOptions()
        {
            IsEssential = true,
        };

        this.Context.Response.Cookies.Append("Sessao", Sessao.Token, CkOptions);


    }

    public void SetContext(HttpContext Context)
    {
        this.Context = Context;
    }
}
