using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class AgendamentoSaverSet : SaverSet<Agendamento>
    {
        public AgendamentoSaverSet(Agendamento OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<Agendamento>

        public override SaverPackInfo ObterSaverPackInfo()
        {



            var SP = CriarSaverPackInfo("recall_agendamentos", "agendamentoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("convocacaoid", o.RefIDs.ConvocacaoID, BDDataTypes.INT);
            SP.Campos.Adicionar("data_agendado", o.DataAgendada, BDDataTypes.DATAHORA);
            SP.Campos.Adicionar("operadorid", o.RefIDs.OperadorID, BDDataTypes.INT);
            SP.Campos.Adicionar("status", o.Status, BDDataTypes.SMALLINT);

            if (SP.NovoRegistro)
            {
                SP.Campos.Adicionar("data", o.Data.DateOuNow(), BDDataTypes.DATAHORA);
            }

            return SP;



        }

        #endregion
    }
}
