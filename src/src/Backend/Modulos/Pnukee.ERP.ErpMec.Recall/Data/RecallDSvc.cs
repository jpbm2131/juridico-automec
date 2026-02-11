using Newtonsoft.Json;
using Pnukee.ERP.Core.BackEnd.Dados;
using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.Data.Fillers;
using Pnukee.ERP.ErpMec.Recall.Data.SaverSets;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.BackEnd.Gerais;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;
using Serilog;

namespace Pnukee.ERP.ErpMec.Recall.Data
{
    internal partial class RecallDSvc : DataLayer
    {
        private readonly EscalaDeCEP _EscalaDeCeps = new();

        public RecallDSvc(IConectores Conectores, ILogger Logger) : base(Conectores, Logger)
        {
        }

        public RecallConfigs ObterConfigsDoCliente(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterConfigsDoCliente(SQLBuilder, ClienteID));
            return new RecallConfigsFiller(DP).ObterObjetoPopulado();
        }



        public RetOk RegistrarArquivo(RegistroDeArquivo Arquivo)
        {
            return Salvar(new ArquivoSaverSet(Arquivo)).ToRetOk();
        }
        public RetOk SalvarLocalizadoDoArquivo(int ArquivoID, string Localizador)
        {
            return BDConector.ExecutarSQL(SQLProvRecall.SalvarLocalizadoDoArquivo(ArquivoID, Localizador));
        }



        public RetOk ExcluirTipoRecall(int RecallTipoID)
        {
            return BDConector.ExecutarSQL(SQLProvRecall.ExcluirTipoRecall(RecallTipoID));
        }

        public bool ChecarRecallExistePeloCodigo(string Codigo, int ClienteID, int IgnorarParaID)
        {
            return BDConector.ObterFlag<long>(SQLProvRecall.ChecarRecallExistePeloCodigo(Codigo, ClienteID, IgnorarParaID), 0) > 0;
        }
        public RetOk SalvarRecall(DTOs.Recall Recall)
        {
            return Salvar(new RecallSaverSet(Recall)).ToRetOk();
        }

        public RetOk MapearDeArquivos(int RecallID, int[] ArquivosIDs)
        {
            foreach (var ArquivoID in ArquivosIDs)
            {
                var Ret = BDConector.ExecutarSQL(SQLProvRecall.CriarMapeamentoDeArquivoParaRecall(RecallID, ArquivoID));
                if (!Ret)
                {
                    return Ret;
                }
            }


            return new RetOk();
        }

        public RetOk RemoverExpiracaoDosArquivos(int[] ArquivosIDs)
        {
            return BDConector.ExecutarSQL(SQLProvRecall.RemoverExpiracaoDosArquivos(ArquivosIDs));
        }

        public DTOs.Recall ObterRecall(int RecallID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterRecall(SQLBuilder, RecallID));
            return new RecallFiller(DP).ObterObjetoPopulado();

        }

        public RecallIdent ObterRecallIdent(int RecallID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterRecallIdent(SQLBuilder, RecallID));
            return new RecallIdentFiller(DP).ObterObjetoPopulado();
        }

        public string ObterUFDaCidade(string Cidade, string CEP)
        {

            if (Cidade.IsNullOrEmpty()) return null;

            if (!CEP.IsNullOrEmpty())
            {
                var UF = _EscalaDeCeps.ObterUFPelaFaixa(CEP);
                if (UF is not null)
                {
                    return UF.Sigla;
                }
            }

            return BDConector.ObterFlag<string>(SQLProvRecall.ObterUFDaCidade(Cidade, CEP), string.Empty);
        }

        public Proprietario[] ObterUltimosProprietariosDaLista(int ListaID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterUltimosProprietariosDaLista(SQLBuilder, ListaID));
            return new ProprietarioFiller(DP).ObterListaPopulada();

        }


        public RetOk AlterarStatusDosChassis(int[] ChassisIDs, StatusDeVeiculo NovoStatus)
        {
            if (ChassisIDs.Length == 0) return new RetOk();
            return BDConector.ExecutarSQL(SQLProvRecall.AlterarStatusDosChassis(ChassisIDs, NovoStatus));
        }

        public Convocacao ObterConvocacao(Convocacao Convocacao, int ChassiID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterConvocacao(SQLBuilder, ChassiID));
            return new ConvocacaoFiller(DP, Convocacao).ObterObjetoPopulado();

        }



        public Proprietario ObterPrimeiroProprietarioDoChassi(int ChassiID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterPrimeiroProprietarioDoChassi(SQLBuilder, ChassiID));
            return new ProprietarioFiller(DP).ObterObjetoPopulado();
        }

        public EnderecoDeProprietario[] ObterEnderecosDoProprietario(int ProprietarioID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterEnderecosDoProprietario(SQLBuilder, ProprietarioID));
            return new EnderecoDeProprietarioFiller(DP).ObterListaPopulada();

        }

        public Contatos ObterContratosDoProprietario(int ProprietarioID)
        {

            var Ret = new Contatos
            {
                RefIDs =
                {
                    ProprietarioID = ProprietarioID
                }
            };

            using var CN = IniciarConexao();

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterTelefonesDoProprietario(SQLBuilder, ProprietarioID));
            Ret.Telefones = new TelefoneFiller(DP).ObterListaPopulada();

            using var DP1 = new ADODataPackSource(BDConector, SQLProvRecall.ObterEmailsDoProprietario(SQLBuilder, ProprietarioID));
            Ret.Emails = new EmailFiller(DP1).ObterListaPopulada();

            return Ret;
        }

        public ConvocacaoAgregada ObterConvocacaoInstance(int ConvocacaoID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterConvocacaoPeloID(SQLBuilder, ConvocacaoID));
            if (DP.Vazio) return null;
            return (ConvocacaoAgregada)new ConvocacaoFiller(DP, new ConvocacaoAgregada()).ObterObjetoPopulado();
        }

        public RetOk AlterarStatusDaConvocacao(int ConvocacaoID, StatusDeConvocacao Status)
        {
            return BDConector.ExecutarSQL(SQLProvRecall.AlterarStatusDaConvocacao(ConvocacaoID, Status));
        }

        public RetOk SalvarRegistrosDeConsultaDeAPI(APIResultInfo[] RetornosDeAPI)
        {

            var Dados = RetornosDeAPI.Select(x => new RegistroDeConsultaDeAPI()
            {
                Dados = JsonConvert.SerializeObject(x.Consulta),
                Data = DateTime.Now,
                Key = x.Key,
                KeyTipo = x.KeyTipo
            }).ToArray();


            return SalvarLista(Dados, (Item) => new RegistroDeConsultaDeAPISaverSet(Item)).ToRetOk();

        }

        public RetOk RegistrarConvocacaoPesquisada(int ConvocacaoID)
        {
            return BDConector.ExecutarSQL(SQLProvRecall.RegistrarConvocacaoPesquisada(ConvocacaoID));
        }

        public RetOk RegistrarBillingsDePesquisa(Billing[] Billings)
        {
            return SalvarLista(Billings, (Item) => new BillingSaverSet(Item)).ToRetOk();
        }


        public bool ValidarConvocacaoDoCliente(int ConvocacaoID, int ClienteID)
        {
            return BDConector.ObterFlag<int>(SQLProvRecall.ValidarConvocacaoDoCliente(SQLBuilder, ConvocacaoID, ClienteID), 0) > 0;
        }

        public RetOk AlterarStatusDoVeiculoDaConvocacao(int ConvocacaoID, StatusDeVeiculo NovoStatus)
        {
            return BDConector.ExecutarSQL(SQLProvRecall.AlterarStatusDoVeiculoDaConvocacao(ConvocacaoID, NovoStatus));
        }

        #region Refatorado



        public RetOk RegistrarLog(RegistroDeLog LogInfo)
        {
            return Salvar(new RegistroDeLogSaverSet(LogInfo)).ToRetOk();
        }


        #endregion
    }
}
