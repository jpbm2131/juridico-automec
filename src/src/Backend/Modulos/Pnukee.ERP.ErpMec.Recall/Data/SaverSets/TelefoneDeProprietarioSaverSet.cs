using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class TelefoneDeProprietarioSaverSet : SaverSet<RegistroDeTelefone>
    {
        public TelefoneDeProprietarioSaverSet(RegistroDeTelefone RegistroDeTelefone) : base(RegistroDeTelefone)
        {
        }

        #region Overrides of SaverSet<RegistroDeTelefoneDeProprietario>

        public override SaverPackInfo ObterSaverPackInfo()
        {

            var SP = CriarSaverPackInfo("recall_proprietarios_telefones", "telid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("proprietarioid", o.RefIDs.ProprietarioID, BDDataTypes.INT);
            SP.Campos.Adicionar("telefone", o.Telefone, BDDataTypes.STRING, 11);
            SP.Campos.Adicionar("status", o.Status, BDDataTypes.TINYINT);

            return SP;


        }

        #endregion
    }
}
