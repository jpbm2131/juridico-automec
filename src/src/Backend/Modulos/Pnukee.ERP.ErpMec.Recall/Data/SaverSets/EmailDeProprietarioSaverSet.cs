using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class EmailDeProprietarioSaverSet : SaverSet<RegistroDeEmail>
    {
        public EmailDeProprietarioSaverSet(RegistroDeEmail RegistroDeEmail) : base(RegistroDeEmail)
        {
        }

        #region Overrides of SaverSet<RegistroDeEmailDeProprietario>

        public override SaverPackInfo ObterSaverPackInfo()
        {
            var SP = CriarSaverPackInfo("recall_proprietarios_emails", "emailid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("proprietarioid", o.RefIDs.ProprietarioID, BDDataTypes.INT);
            SP.Campos.Adicionar("email", o.Email, BDDataTypes.STRING, 255);
            SP.Campos.Adicionar("status", o.Status, BDDataTypes.INT);

            return SP;

        }

        #endregion
    }
}
