using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class BillingSaverSet : SaverSet<Billing>
    {
        public BillingSaverSet(Billing OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<Billing>

        public override SaverPackInfo ObterSaverPackInfo()
        {
            var SP = CriarSaverPackInfo("recall_consultas_billing", "consultaid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("_clienteid", o.ClienteID, BDDataTypes.INT);
            SP.Campos.Adicionar("data", o.Data, BDDataTypes.DATAHORA);
            SP.Campos.Adicionar("veiculoid", o.VeiculoID, BDDataTypes.INT);
            SP.Campos.Adicionar("custo", o.Custo, BDDataTypes.DECIMAL);
            SP.Campos.Adicionar("valor", o.Valor, BDDataTypes.DECIMAL);
            SP.Campos.Adicionar("info", o.Info, BDDataTypes.STRING, 255);
            SP.Campos.Adicionar("consolidado", o.Consolidado, BDDataTypes.BOOLEAN);

            return SP;
        }

        #endregion
    }
}
