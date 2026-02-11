using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Juridico.Data.SaverSets
{
    internal class UnidadeSaverSet : SaverSet<Unidade>
    {
        public UnidadeSaverSet(Unidade Unidade) : base(Unidade)
        {
        }

        #region Overrides of SaverSet<Unidade>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("juridico_unidades", "unidadeid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("_clienteid", o.ClienteID, BDDataTypes.SMALLINT);
            SP.Campos.Adicionar("unidade", o.Nome, BDDataTypes.STRING, 30);


            return SP;


        }

        #endregion
    }
}
