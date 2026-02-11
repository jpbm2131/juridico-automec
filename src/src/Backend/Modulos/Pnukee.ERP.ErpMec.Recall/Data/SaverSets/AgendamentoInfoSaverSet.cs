using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class AgendamentoInfoSaverSet : SaverSet<AgendamentoInfo>
    {
        public AgendamentoInfoSaverSet(AgendamentoInfo OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<AgendamentoInfo>

        public override SaverPackInfo ObterSaverPackInfo()
        {

            var SP = CriarSaverPackInfo("recall_agendamentos_info", "agendamentoinfoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("agendamentoid", o.RefIDs.AgendamentoID, BDDataTypes.SMALLINT);
            SP.Campos.Adicionar("os", o.OS, BDDataTypes.STRING, 30);
            SP.Campos.Adicionar("valor", o.Valor, BDDataTypes.DECIMAL);

            return SP;


        }

        #endregion
    }
}
