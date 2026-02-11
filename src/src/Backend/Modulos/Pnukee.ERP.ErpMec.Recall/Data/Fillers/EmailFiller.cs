using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class EmailFiller : DataFiller<RegistroDeEmail>
    {
        public EmailFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public EmailFiller(DataPackSource DataPackSource, RegistroDeEmail Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<RegistroDeEmailDeProprietario>

        protected override void Popular(RegistroDeEmail o, DataPack Dados)
        {

            o.RegistroID = Dados.ObterDataInt("emailid");
            o.Email = Dados.ObterDataString("email");
            o.Status = (StatusDeEmailDeProprietario)Dados.ObterDataInt("status");
            o.RefIDs.ProprietarioID = Dados.ObterDataInt("proprietarioid");
        }

        #endregion
    }
}
