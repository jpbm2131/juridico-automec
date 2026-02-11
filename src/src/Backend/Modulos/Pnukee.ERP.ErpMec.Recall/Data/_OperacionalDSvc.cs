using System.Data;
using Pnukee.ERP.ErpMec.Recall.Data.Fillers;
using Pnukee.ERP.ErpMec.Recall.Data.SaverSets;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data
{
    internal partial class RecallDSvc
    {
        public RecallParaConvocacao[] ObterRecallsParaOperacao(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterRecallsParaOperacao(SQLBuilder, ClienteID));
            return new RecallParaConvocacaoFiller(DP).ObterListaPopulada();
        }

        public int[] ObterIDsDeVeiculosParaOperacao(int RecallID)
        {

            var TBL = BDConector.ObterDataTable(SQLProvRecall.ObterIDsDeVeiculosParaOperacao(SQLBuilder, RecallID));
            return TBL.ToArray(row => row.Field<int>(0));
        }

        public RetOk SalvarCovocacao(Convocacao Convocacao)
        {
            return Salvar(new ConvocacaoSaverSet(Convocacao)).ToRetOk();
        }

        public RetOk SetarVeiculoPesquisado(int VeiculoID)
        {
            return BDConector.ExecutarSQL(SQLProvRecall.SetarVeiculoPesquisado(VeiculoID));
        }

        public RetOk SalvarAgendamentoInfo(AgendamentoInfo AgendamentoInfo)
        {
            return Salvar(new AgendamentoInfoSaverSet(AgendamentoInfo)).ToRetOk();
        }

        public RetOk AdicionarObservacao(ObservacaoDeConvocacao Obs)
        {
            return Salvar(new ObservacaoDeConvocacaoSaverSet(Obs)).ToRetOk();
        }

        public Convocacao[] ObterConvocacoesDosVeiculos(int[] VeiculosIDs)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterConvocacoesDosVeiculos(SQLBuilder, VeiculosIDs));
            return new ConvocacaoFiller(DP).ObterListaPopulada();

        }

        public InformacoesDeAgendamento[] ObterAgendamentosDoRecall(int RecallID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterAgendamentosDoRecall(SQLBuilder, RecallID));
            return new InformacoesDeAgendamentoFiller(DP).ObterListaPopulada();

        }
    }
}
