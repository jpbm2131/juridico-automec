using Newtonsoft.Json.Linq;
using Pnukee.ERP.Core.BackEnd.Dados;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.ERP.Modulos.Identidades.Data.Fillers;
using Pnukee.ERP.Modulos.Identidades.Data.SaverSets;
using Pnukee.ERP.Modulos.Identidades.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;
using Serilog;

namespace Pnukee.ERP.Modulos.Identidades.Data
{
    public class IdentidadesDSvc : DataLayer
    {
        private const string SESSAO_STORE_KEY = "Sessoes.ERP_SID_";

        public IdentidadesDSvc(IConectores Conectores, ILogger Logger) : base(Conectores, Logger)
        {
        }
        public string ObterHashDeSenhaDoOperador(int OperadorID)
        {
            return BDConector.ObterFlag<string>(SQLProvAuth.ObterHashDeSenhaDoOperador(SQLBuilder, OperadorID), null);
        }

        public Operador ObterOperadorPeloUsername(string Username)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterOperadorPeloUsername(SQLBuilder, Username));
            return new OperadorFiller(DP).ObterObjetoPopulado();
        }

        public OperadorInfo ObterOperadorInfo(int OperadorID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterOperadorInfo(SQLBuilder, OperadorID));
            return new OperadorInfoFiller(DP).ObterObjetoPopulado();
        }

        public RetOk PersistirSessao(Sessao Sessao, DateTimeOffset TTL)
        {
            if (Sessao == null) throw new ArgumentNullException(nameof(Sessao));

            try
            {
                var Ret = Conectores.Redis.AddAsync<Sessao>(SESSAO_STORE_KEY + Sessao.Operador.RegistroID, Sessao, TTL).Result;
                return new RetOk();
            } catch (Exception e)
            {
                return new RetOk(e);
            }
        }


        public Associacao[] ObterAssociacoesDoOperador(int OperadorID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterAssociacoesDoOperador(SQLBuilder, OperadorID));
            return new AssociacaoFiller(DP).ObterListaPopulada();
        }

        public IERPCliente ObterClientePeloID(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterClientePeloID(SQLBuilder, ClienteID));
            return new ClienteFiller(DP).ObterObjetoPopulado();
        }

        public string ObterSessaoDoOperador(int OperadorID)
        {

            try
            {
                var Ret = Conectores.Redis.GetAsync<object>(SESSAO_STORE_KEY + OperadorID).Result;
                return Ret.ToString();
            } catch (Exception)
            {
                return null;
            }


        }

        public void ExcluirSessao(ISessao Sessao)
        {
            try
            {
                Conectores.Redis.RemoveAsync(SESSAO_STORE_KEY + Sessao.Operador.RegistroID);
            } catch
            {
                //Nada
            }

        }

        public IOperador[] ObterOperadoresDoCliente(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterOperadoresDoCliente(SQLBuilder, ClienteID));
            return new OperadorFiller(DP).ObterListaPopulada();
        }

        public RetornoDeOperacao<Operador> CadastrarOperador(string Nome, string Username, string HashSenha, ClassesDeAcesso ClassesDeAcesso)
        {
            var Operador = new Operador()
            {
                Nome = Nome
            };
            return Salvar(new OperadorSaverSet(Operador, Username, HashSenha, ClassesDeAcesso));
        }
        public RetornoDeOperacao<Associacao> SalvarAssociacao(Associacao Associacao)
        {
            return Salvar(new AssociacaoSaverSet(Associacao));
        }

        public Associacao[] ObterAssociacoesDoCliente(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterAssociacoesDoCliente(SQLBuilder, ClienteID));
            return new AssociacaoFiller(DP).ObterListaPopulada();
        }
        public RetornoDeOperacao<PerfilDeOperador> SalvarPerfil(PerfilDeOperador Perfil)
        {
            return Salvar(new PerfilDeOperadorSaverSet(Perfil));
        }
        public PerfilDeOperador[] ObterPerfisDoCliente(int ClienteID, string Modulo)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterPerfisDoCliente(SQLBuilder, ClienteID, Modulo));
            return new PerfilDeOperadorFiller(DP).ObterListaPopulada();
        }

        public PerfilDeOperador ObterPerfilDeOperadoresPeloID(int PerfilID, string Modulo)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterPerfilDeOperadoresPeloID(SQLBuilder, PerfilID, Modulo));
            return new PerfilDeOperadorFiller(DP).ObterObjetoPopulado();
        }


        public OperadorComPermissoes[] ObterOperadoresDoPerfil(int PerfilID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterOperadoresDoPerfil(SQLBuilder, PerfilID));
            return new OperadorComPermissoesFiller(DP).ObterListaPopulada();
        }

        public RetOk SalvarPermissoesDoOperador(OperadorComPermissoes Operador, int ClienteID, bool SalvarProibicoes = false)
        {

            return BDConector.ExecutarSQL(SQLProvAuth.SalvarPermissoesDoOperador(Operador, ClienteID, true));

        }

        public RetOk ExcluirPerfilDeOperador(int PerfilID)
        {
            return BDConector.ExecutarSQL(SQLProvAuth.ExcluirPerfilDeOperador(PerfilID));
        }

        public OperadorInfo[] ObterInformacoesDeOperadoresDosIDs(int[] IDs)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterInformacoesDeOperadoresDosIDs(SQLBuilder, IDs));
            return new OperadorInfoFiller(DP).ObterListaPopulada();

        }

        public KeyValuePair<int, string>[] ObterEmailsDeOperadoresPelosIDs(int[] IDs)
        {
            var Ret = new List<KeyValuePair<int, string>>();
            using var Tbl = BDConector.ObterDataTable(SQLProvAuth.ObterEmailsDeOperadoresPelosIDs(SQLBuilder, IDs));
            using var DR = Tbl.CreateDataReader();

            while (DR.Read())
            {
                Ret.Add(new KeyValuePair<int, string>(DR.GetInt32(0), DR.GetString(1)));
            }

            return Ret.ToArray();
        }

        public PerfilAssociadoMap[] ObterPerfisAssociados(int ClienteID, int[] OperadorIDs, string Modulo)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterPerfisAssociados(SQLBuilder, ClienteID, OperadorIDs, Modulo));
            return new PerfilAssociadoMapFiller(DP).ObterListaPopulada();
        }

        public bool ConfirmarEmailUnico(string Email, int IgnorarParaID)
        {
            return BDConector.ObterFlag<long>(SQLProvAuth.ConfirmarEmailUnico(SQLBuilder, Email, IgnorarParaID), 0) == 0;
        }

        public RetOk SalvarInfoDoOperador(OperadorInfo OperadorInfo)
        {
            return Salvar<OperadorInfo>(new OperadorInfoSaverSet(OperadorInfo)).ToRetOk();
        }


        public RetOk MapearPerfilParaOperador(int OperadorID, int PerfilID)
        {
            var Existe = BDConector.ObterFlag<long>(SQLProvAuth.ObterQuantOperadorIDxPerfilIDMap(OperadorID, PerfilID), 0) > 0;
            if (Existe) return new RetOk();
            return BDConector.ExecutarSQL(SQLProvAuth.MapearPerfilParaOperador(OperadorID, PerfilID));
        }

        public async Task<RetOk> DesconectarOperador(int OperadorID)
        {
            var Ret = await Conectores.Redis.RemoveAsync(SESSAO_STORE_KEY + OperadorID.ToString());
            if (Ret)
            {
                return new RetOk();
            } else
            {
                return new RetOk(new ERPException("Não foi possível excluir o registro de sessão"));
            }
        }

        public string ObterUsernameDoOperador(int OperadorID)
        {
            return BDConector.ObterFlag<string>(SQLProvAuth.ObterUsernameDoOperador(SQLBuilder, OperadorID), null);
        }

        public RetOk ResetarSenha(int OperadorID, string HashSenha)
        {
            return BDConector.ExecutarSQL(SQLProvAuth.ResetarSenha(OperadorID, HashSenha));
        }

        public RetOk SalvarOperador(Operador Operador)
        {
            return Salvar(new OperadorSaverSet(Operador)).ToRetOk();
        }

        public RetOk AtualizarEmail(int OperadorID, string Email)
        {
            return BDConector.ExecutarSQL(SQLProvAuth.AtualizarEmail(OperadorID, Email));
        }

        public RetOk AlterarSenhaDoOperador(int OperadorID, string HashSenha)
        {
            return BDConector.ExecutarSQL(SQLProvAuth.AlterarSenhaDoOperador(OperadorID, HashSenha));
        }

        public async void RemoverFlagDeAlteracaoDeSenhaDaSessao(int OperadorID)
        {
            var Sessao = ObterSessaoDoOperador(OperadorID);
            if (Sessao.IsNullOrEmpty()) return;

            var J = JObject.Parse(Sessao);

            J["Operador"]["RequerTrocaDeSenha"] = false;
            J["RequerTrocaDeSenha"] = false;

            try
            {
                var TTLVal = Conectores.Redis.Database.KeyTimeToLive(SESSAO_STORE_KEY + OperadorID);
                if (TTLVal.HasValue)
                {
                    var TTL = new DateTimeOffset(DateTime.Now).AddTicks(TTLVal.Value.Ticks);
                    await Conectores.Redis.AddAsync<string>(SESSAO_STORE_KEY + OperadorID, J.ToString(), TTL);
                } else
                {
                    await Conectores.Redis.AddAsync<string>(SESSAO_STORE_KEY + OperadorID, J.ToString());
                }

            } catch (Exception e)
            {
                Log.Error(e, "Ocorreu um erro no processo de remoção de Flag de Alteração de senha da sessão.");
            }
        }

        public void RegistrarLogon(int OperadorID)
        {
            BDConector.ExecutarSQL(SQLProvAuth.RegistrarLogon(OperadorID));
        }
    }
}
