using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class TelefoneFiller : DataFiller<RegistroDeTelefone>
    {
        public TelefoneFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public TelefoneFiller(DataPackSource DataPackSource, RegistroDeTelefone Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<RegistroDeTelefoneDeProprietario>

        protected override void Popular(RegistroDeTelefone o, DataPack Dados)
        {

            o.RegistroID = Dados.ObterDataInt("telid");
            o.Telefone = Dados.ObterDataString("telefone");
            o.RefIDs.ProprietarioID = Dados.ObterDataInt("proprietarioid");
            o.Status = (StatusDeTelefoneDeProprietario)Dados.ObterDataInt("status");
        }

        #endregion
    }
}
