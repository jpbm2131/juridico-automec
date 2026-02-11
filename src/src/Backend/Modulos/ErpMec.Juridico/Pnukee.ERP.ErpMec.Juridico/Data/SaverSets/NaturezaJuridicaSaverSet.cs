using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Juridico.Data.SaverSets
{
    internal class NaturezaJuridicaSaverSet : SaverSet<NaturezaJuridica>
    {
        public NaturezaJuridicaSaverSet(NaturezaJuridica NaturezaJuridica) : base(NaturezaJuridica)
        {
        }

        #region Overrides of SaverSet<NaturezaJuridica>

        public override SaverPackInfo ObterSaverPackInfo()
        {



            var SP = CriarSaverPackInfo("juridico_naturezas", "naturezajuridicaid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("_clienteid", o.ClienteID, BDDataTypes.INT);
            SP.Campos.Adicionar("natureza", o.Nome.PCase(), BDDataTypes.STRING, 30);
            SP.Campos.Adicionar("tagbgcolor", o.TagBgColor.PCase(), BDDataTypes.STRING, 7);
            SP.Campos.Adicionar("tagfgcolor", o.TagFgColor.PCase(), BDDataTypes.STRING, 7);

            return SP;



        }

        #endregion
    }
}
