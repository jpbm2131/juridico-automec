using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class StatusFiller : DataFiller<Status>
    {
        public StatusFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public StatusFiller(DataPackSource DataPackSource, Status Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Probabilidade>

        protected override void Popular(Status o, DataPack Dados)
        {
            o.TagFgColor = Dados.ObterDataString("tagfgcolor");
            o.TagBgColor = Dados.ObterDataString("tagbgcolor");
            o.Nome = Dados.ObterDataString("status");
            o.RegistroID = Dados.ObterDataInt("statusid");
            o.ClienteID = Dados.ObterDataInt("_clienteid");

        }

        #endregion
    }
}
