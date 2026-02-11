using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class InformacoesDeAgendamentoFiller : DataFiller<InformacoesDeAgendamento>
    {
        public InformacoesDeAgendamentoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public InformacoesDeAgendamentoFiller(DataPackSource DataPackSource, InformacoesDeAgendamento Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<DataDeAgendamento>

        protected override void Popular(InformacoesDeAgendamento o, DataPack Dados)
        {
            o.DataAgendamento = Dados.ObterDataDate("data_agendado");
            o.RefIDs.ConvocacaoID = Dados.ObterDataInt("convocacaoid");
            o.OS = Dados.ObterDataString("os");
            o.Valor = Dados.ObterDataDec("valor");
        }

        #endregion
    }
}
