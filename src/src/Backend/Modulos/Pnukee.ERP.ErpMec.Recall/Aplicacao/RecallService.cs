using Pnukee.ERP.Core.BackEnd.Kernel;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.Aplicacao.Commands;
using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.Data;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Apps;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.BackEnd.Gerais;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD;
using Serilog;

namespace Pnukee.ERP.ErpMec.Recall.Aplicacao
{
    internal partial class RecallService : ServiceBase<RecallDSvc, ISistema>, IOperadoresSource
    {
        private readonly Dictionary<int, IOperador[]> _OperadoresCache = new();
        public RecallService(ISistema Sistema) : base(Sistema)
        {
        }

        private BDConexaoControle IniciacConexaoDeLote()
        {
            return Data.IniciarConexao();
        }
        private BDTransacaoControle IniciaTransacao()
        {
            return Data.ObterBDConector().IniciarTransacao();
        }
        #region Overrides of ServiceBase<RecallDSvc,ISistema>

        protected override RecallDSvc ObterDataLayer(IConectores Conectores, ILogger Logger)
        {
            return new RecallDSvc(Conectores, Logger);
        }

        #endregion

        #region Implementation of IOperadoresSource

        public IOperador[] ObterOperadores(int ClienteID, bool IgnorarCache = false)
        {
            if (!_OperadoresCache.ContainsKey(ClienteID) || IgnorarCache)
            {
                var APP = Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>();
                _OperadoresCache.Add(ClienteID, APP.ObterOperadoresDoCliente(ClienteID));
            }

            return _OperadoresCache[ClienteID];
        }

        public IOperador ObterOperador(int OperadorID, int ClienteID)
        {
            return ObterOperadores(ClienteID).FirstOrDefault(x => x.RegistroID.Equals(OperadorID), new OperadorIndefinido() { RegistroID = OperadorID });
        }

        #endregion



        public RecallConfigs ObterConfigsDoCliente(int ClienteID)
        {
            return Data.ObterConfigsDoCliente(ClienteID);
        }


        public RetOk RegistrarArquivo(RegistroDeArquivo Arquivo)
        {
            return Data.RegistrarArquivo(Arquivo);
        }

        public RetOk SalvarLocalizadoDoArquivo(int RegistroID, string Localizador)
        {
            return Data.SalvarLocalizadoDoArquivo(RegistroID, Localizador);

        }


        public RetOk ExcluirTipoRecall(int RecallTipoID)
        {
            return Data.ExcluirTipoRecall(RecallTipoID);
        }

        public bool ChecarRecallExistePeloCodigo(string Codigo, int ClienteID, int IgnorarParaID)
        {
            return Data.ChecarRecallExistePeloCodigo(Codigo.Trim().Replace(" ", ""), ClienteID, IgnorarParaID);
        }



        public DTOs.Recall ObterRecall(int RecallID)
        {
            return Data.ObterRecall(RecallID);
        }

        public RetOk MapearArquivo(int RecallID, int ArquivoID)
        {

            using var Trans = this.ObterBDConector().IniciarTransacao();

            var RetArquivosMap = Data.MapearDeArquivos(RecallID, new[] { ArquivoID });
            if (!RetArquivosMap)
            {
                Log
                    .AddVar("RecallID", RecallID)
                    .AddVar("ArquivoID", ArquivoID)
                    .ToError(RetArquivosMap.Exception, $"Ocorreu erro criando o mapa de arquivo=>Recall");
                Trans.Cancelar();
                return RetArquivosMap;
            }

            var RetFiles = Data.RemoverExpiracaoDosArquivos(new[] { ArquivoID });
            if (!RetFiles)
            {

                Log
                    .AddVar("RecallID", RecallID)
                    .AddVar("ArquivosIDs", ArquivoID)
                    .ToError(RetArquivosMap.Exception, $"Ocorreu erro removendo a expiração dos arquivos");
                Trans.Cancelar();
                return RetFiles;
            }

            Trans.Confirmar();
            return new RetOk();
        }

        public RecallIdent ObterRecallIdent(int RecallID)
        {
            return Data.ObterRecallIdent(RecallID);
        }


        private class OperadorIndefinido : IOperador
        {
            public OperadorIndefinido()
            {
                this.Nome = "Não Disponível";
            }
            public int RegistroID { get; internal set; }
            public string Nome { get; internal set; }
        }

        private RetOk SalvarContatosDoProprietario(Proprietario Proprietario)
        {

            using var Trans = Data.ObterBDConector().IniciarTransacao();

            if (Proprietario.Contatos.Telefones.SafeCount() > 0)
            {
                foreach (var Telefone in Proprietario.Contatos.Telefones)
                {

                    Telefone.RefIDs.ProprietarioID = Proprietario.RegistroID;
                    var Ret = Data.SalvarTelefone(Telefone);
                    if (!Ret)
                    {
                        Trans.Cancelar();
                        Log
                            .AddVar("Proprietario", Proprietario)
                            .AddVar("Telefone", Telefone)
                            .ToError(Ret.Exception, $"Ocorreu um erro registrando o telefone do proprietario do veículo: #{Proprietario.RefIDs.VeiculoID:VeículoID}");
                        return Ret;
                    }
                }
            }
            if (Proprietario.Contatos.Emails.SafeCount() > 0)
            {
                foreach (var Email in Proprietario.Contatos.Emails)
                {


                    Email.RefIDs.ProprietarioID = Proprietario.RegistroID;
                    var Ret = Data.SalvarEmail(Email);
                    if (!Ret)
                    {
                        Trans.Cancelar();
                        Log
                            .AddVar("Proprietario", Proprietario)
                            .AddVar("Email", Email)
                            .ToError(Ret.Exception, $"Ocorreu um erro registrando o email do proprietario do veículo: #{Proprietario.RefIDs.VeiculoID:VeículoID}");
                        return Ret;
                    }
                }
            }

            Trans.Confirmar();
            return new RetOk();

        }

        public RetornoDeOperacao<ResultadoDeAtualizacaoDeProprietario> AtualizarProprietario(ConvocacaoAgregada Convocacao)
        {

            var Cmd = new AtualizarProprietarioCmd(this, Convocacao);
            var Result = Cmd.Execute();
            if (!Result)
            {
                return Result.ToRetornoDeOperacaoException<ResultadoDeAtualizacaoDeProprietario>();
            }

            return new RetornoDeOperacao<ResultadoDeAtualizacaoDeProprietario>(Cmd.Result);

        }

        internal RetOk RegistrarDadosDaConsulta(APIResultInfo[] RetornosDeAPI)
        {

            return Data.SalvarRegistrosDeConsultaDeAPI(RetornosDeAPI);

        }

        #region Refatorado

        public RetOk SalvarStatusDoObjeto(IObjetoIndexado Objeto, Enum Status)
        {
            return Data.SalvarStatusDoObjeto(Objeto, Status);
        }

        public RetOk RegistrarLog(RegistroDeLog LogInfo)
        {
            return Data.RegistrarLog(LogInfo);

        }

        #endregion


    }
}
