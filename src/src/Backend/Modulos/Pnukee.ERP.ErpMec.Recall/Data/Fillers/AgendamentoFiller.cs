using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class AgendamentoFiller : DataFiller<Agendamento>
    {
        public AgendamentoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public AgendamentoFiller(DataPackSource DataPackSource, Agendamento Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Agendamento>

        protected override void Popular(Agendamento o, DataPack Dados)
        {
            o.RegistroID = Dados.ObterDataInt("agendamentoid");
            o.Data = Dados.ObterDataDate("data");
            o.DataAgendada = Dados.ObterDataDate("data_agendado");
            o.RefIDs.ConvocacaoID = Dados.ObterDataInt("convocacaoid");
            o.RefIDs.OperadorID = Dados.ObterDataInt("operadorid");
            o.Status = (StatusDeAgendamento)Dados.ObterDataInt("status");
        }

        #endregion
    }
}
