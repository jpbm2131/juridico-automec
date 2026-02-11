using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.ERP.Core.BackEnd.Kernel;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.ERP.Modulos.Identidades.Data;
using Pnukee.ERP.Modulos.Identidades.DTOs;
using Pnukee.Framework.Net.Utils;
using Serilog;

namespace Pnukee.ERP.Modulos.Identidades.Aplicacao
{
    public class IdentidadesSvc : ServiceBase<IdentidadesDSvc, ISistema>
    {

        public IdentidadesSvc(ISistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of ServiceBase<IdentidadesDSvc,Sistema<ERPConfigs,ERPApp>>

        protected override IdentidadesDSvc ObterDataLayer(IConectores Conectores, ILogger Logger)
        {
            return new IdentidadesDSvc(Conectores, Logger);
        }

        #endregion

        public Operador ObterOperadorPeloUsername(string Username)
        {
            return Data.ObterOperadorPeloUsername(Username);
        }

        public string ObterHashDeSenhaDoOperador(int OperadorID)
        {
            return Data.ObterHashDeSenhaDoOperador(OperadorID);
        }

        public RetOk PersistirSessao(Sessao Sessao, int TTLSessaoEmMinutos)
        {
            var TTL = new DateTimeOffset(DateTime.Now.AddMinutes(TTLSessaoEmMinutos));
            return Data.PersistirSessao(Sessao, TTL);

        }

        public OperadorInfo ObterOperadorInfo(int OperadorID)
        {
            return Data.ObterOperadorInfo(OperadorID);
        }

        public Associacao[] ObterAssociacoesDoOperador(int OperadorID)
        {
            return Data.ObterAssociacoesDoOperador(OperadorID);
        }

        public IERPCliente ObterClientePeloID(int ClienteID)
        {
            return Data.ObterClientePeloID(ClienteID);
        }

        public RetornoDeOperacao<TokenInfo> ParseToken(string CriptoKey, string Token)
        {

            try
            {

                var JStrData = Crypto.Decrypt(Token, CriptoKey);
                var JData = JObject.Parse(JStrData);

                var Ret = new TokenInfo()
                {
                    Expiracao = DateTimeOffset.FromUnixTimeSeconds(JData.Value<long>("tkexp")).LocalDateTime,
                    OperadorID = JData.Value<int>("oid"),
                    SessaoID = JData.Value<string>("sid")
                };

                return new RetornoDeOperacao<TokenInfo>(Ret);

            } catch (Exception E)
            {
                return new RetornoDeOperacao<TokenInfo>(new ERPException("Token Inválido", E, true));
            }

        }

        public string GerarTokenDeSessao(string CriptoKey, Guid SessaoID, int OperadorID, int ExpiracaoEmMinutos)
        {
            var ObjToken = new
            {
                sid = SessaoID.ToString(),
                oid = OperadorID,
                tkexp = DateTime.Now.AddMinutes(ExpiracaoEmMinutos).Subtract(DateTime.UnixEpoch).TotalSeconds //UnixTime
            };

            var Json = JsonConvert.SerializeObject(ObjToken);

            return Crypto.Encrypt(Json, CriptoKey);
        }

        public Sessao ObterSessaoDoOperador(int OperadorID)
        {
            var JSessao = Data.ObterSessaoDoOperador(OperadorID);
            if (JSessao.IsNullOrEmpty()) return null;
            return Sessao.Restore(JSessao);
        }

        public void Logoff(ISessao Sessao)
        {
            Data.ExcluirSessao(Sessao);
        }

        public IOperador[] ObterOperadoresDoCliente(int ClienteID)
        {
            return Data.ObterOperadoresDoCliente(ClienteID);
        }

        public RetornoDeOperacao<Operador> AdicionarOperador(string Nome, string Username, string Senha)
        {

            var HashSenha = PasswordHelper.PasswordHelper.GerarHashDeCredenciais(new Credenciais(Username, Senha));
            if (HashSenha.IsNullOrEmpty())
            {
                return new RetornoDeOperacao<Operador>(new ERPException("Não foi possível gerar o hash de senha das credenciais fornecidas"));
            }

            return Data.CadastrarOperador(Nome, Username, HashSenha, ClassesDeAcesso.NORMAL);


        }


        public RetornoDeOperacao<Associacao> CriarAssociacao(NovoOperador Operador, int OperadorID)
        {
            var Associacao = new Associacao()
            {
                Bloqueado = Operador.Bloqueado,
                ClasseDeAcesso = ClassesDeAcesso.NORMAL,
                ClienteID = Operador.ClienteID,
                Permissoes = Operador.Permissoes,
                Proibicoes = Operador.Proibicoes,
                OperadorID = OperadorID,
                HomePage = Operador.HomePage
            };

            return Data.SalvarAssociacao(Associacao);

        }

        public OperadorComPermissoes[] ObterOperadorsComPermissoesDoCliente(int ClienteID)
        {
            var Operadores = Data.ObterOperadoresDoCliente(ClienteID);
            var Associacoes = Data.ObterAssociacoesDoCliente(ClienteID);

            List<OperadorComPermissoes> ColRet = new();

            foreach (var Operador in Operadores)
            {

                var Associacao = Associacoes.FirstOrDefault(x => x.OperadorID.Equals(Operador.RegistroID));

                if (Associacao is not null)
                {
                    ColRet.Add(new OperadorComPermissoes()
                    {
                        ClasseDeAcesso = Associacao.ClasseDeAcesso,
                        Nome = Operador.Nome,
                        Permissoes = Associacao.Permissoes,
                        Proibicoes = Associacao.Proibicoes,
                        RegistroID = Operador.RegistroID
                    });
                }

            }

            return ColRet.ToArray();

        }
        public RetornoDeOperacao<PerfilDeOperador> SalvarPerfil(PerfilDeOperador Perfil)
        {
            return Data.SalvarPerfil(Perfil);
        }


        public PerfilDeOperador[] ObterPerfisDoCliente(int ClienteID, string Modulo)
        {

            return Data.ObterPerfisDoCliente(ClienteID, Modulo);

        }

        public PerfilDeOperador ObterPerfilDeOperadoresPeloID(int PerfilID, string Modulo)
        {
            return Data.ObterPerfilDeOperadoresPeloID(PerfilID, Modulo);
        }


        public OperadorComPermissoes[] ObterOperadoresDoPerfil(int PerfilID)
        {
            return Data.ObterOperadoresDoPerfil(PerfilID);
        }

        public RetOk SalvarPermissoesDoOperador(OperadorComPermissoes Operador, int ClienteID)
        {
            return Data.SalvarPermissoesDoOperador(Operador, ClienteID);
        }

        public RetOk ExcluirPerfilDeOperador(PerfilDeOperador Perfil)
        {
            return Data.ExcluirPerfilDeOperador(Perfil.RegistroID);
        }

        public OperadorInfo[] ObterInformacoesDeOperadoresDosIDs(int[] IDs)
        {
            return Data.ObterInformacoesDeOperadoresDosIDs(IDs);
        }

        public KeyValuePair<int, string>[] ObterEmailsDeOperadoresPelosIDs(int[] IDs)
        {
            return Data.ObterEmailsDeOperadoresPelosIDs(IDs);
        }

        public PerfilAssociadoMap[] ObterPerfisAssociados(int ClienteID, int[] OperadorIDs, string Modulo)
        {
            return Data.ObterPerfisAssociados(ClienteID, OperadorIDs, Modulo);
        }

        public bool ConfirmarEmailUnico(string Email, int IgnorarParaID = 0)
        {
            return Data.ConfirmarEmailUnico(Email, IgnorarParaID);

        }

        public RetOk SalvarInfoDoOperador(OperadorInfo OperadorInfo)
        {
            return Data.SalvarInfoDoOperador(OperadorInfo);
        }

        public RetOk MapearPerfilParaOperador(int OperadorID, int PerfilID)
        {

            return Data.MapearPerfilParaOperador(OperadorID, PerfilID);

        }

        public async Task<RetOk> DesconectarOperador(int OperadorID)
        {
            return await Data.DesconectarOperador(OperadorID);
        }



        public RetOk ResetarSenha(int OperadorID, string Email = null)
        {
            if (Email.IsNullOrEmpty())
            {
                Email = Data.ObterUsernameDoOperador(OperadorID);
                if (Email.IsNullOrEmpty())
                {
                    var Ex = new ERPWStatusException(404, "Não foi encontrado registro para o operador");
                    Log.AddVar("OperadorID", OperadorID).ToError(Ex);
                    return new RetOk(Ex);
                }

            }

            var HashSenha = PasswordHelper.PasswordHelper.GerarHashDeCredenciais(new Credenciais(Email, Email));
            if (HashSenha.IsNullOrEmpty())
            {
                var Ex = new ERPException("Não foi possível gerar o hash de senha das credenciais fornecidas");
                Log.AddVar("OperadorID", OperadorID).ToError(Ex);
                return new RetOk(Ex);
            }

            return Data.ResetarSenha(OperadorID, HashSenha);
        }

        public RetOk SalvarOperador(int ClienteID, IOperador Operador, string Email, bool EhEmailRedefinido)
        {
            if (EhEmailRedefinido)
            {
                if (!Framework.Net.Cadastal.Contatos.Email.Validar(Email))
                {
                    return new RetOk(new ERPException("Não é um e-mail válido"));
                }
                if (!this.ConfirmarEmailUnico(Email, Operador.RegistroID))
                {

                    Log.AddVar("Operador", Operador)
                        .AddVar("Username", Email)
                        .ToError($"O username já está em uso por outro operador.");

                    return new RetOk(new ERPWStatusException(400, "O username/email já está em uso por outro operador."));
                }
            }

            using var Trans = Data.ObterBDConector().IniciarTransacao();

            var RetSalva = Data.SalvarOperador(new DTOs.Operador()
            {
                Nome = Operador.Nome,
                RegistroID = Operador.RegistroID
            });

            if (!RetSalva)
            {
                Trans.Cancelar();
                Log.AddVar("ClienteID", ClienteID)
                    .AddVar("Operador", Operador)
                    .AddVar("Email", Email)
                    .AddVar("EhEmailRedefinido", EhEmailRedefinido).ToError(RetSalva.Exception);
                return RetSalva;
            }

            if (EhEmailRedefinido)
            {
                var UpdEmailRet = Data.AtualizarEmail(Operador.RegistroID, Email);
                if (!UpdEmailRet)
                {
                    Trans.Cancelar();
                    Log.AddVar("ClienteID", ClienteID)
                        .AddVar("Operador", Operador)
                        .AddVar("Email", Email)
                        .ToError(UpdEmailRet.Exception);
                    return UpdEmailRet;
                }
                var RetSenha = ResetarSenha(Operador.RegistroID, Email);
                if (!RetSenha)
                {
                    Trans.Cancelar();
                    Log.AddVar("ClienteID", ClienteID)
                        .AddVar("Operador", Operador)
                        .AddVar("Email", Email)
                        .ToError(RetSenha.Exception);
                    return RetSenha;
                }
            }

            Trans.Confirmar();
            return new RetOk();


        }

        public RetOk SalvarPermissoes(int ClienteID, OperadorComPermissoes Operador)
        {
            return Data.SalvarPermissoesDoOperador(Operador, ClienteID, true);
        }

        public RetOk SalvarAssociacao(Associacao Associacao)
        {
            return Data.SalvarAssociacao(Associacao).ToRetOk();
        }

        public RetOk AlterarSenhaDoOperador(int OperadorID, string HashSenha)
        {

            var Ret = Data.AlterarSenhaDoOperador(OperadorID, HashSenha);
            if (!Ret) return Ret;

            Data.RemoverFlagDeAlteracaoDeSenhaDaSessao(OperadorID);

            return Ret;
        }

        public void RegistrarLogon(int OperadorID)
        {

            Data.RegistrarLogon(OperadorID);

        }
    }
}
