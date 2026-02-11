using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class AudienciaFiller : DataFiller<Audiencia>
    {
        public AudienciaFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public AudienciaFiller(DataPackSource DataPackSource, Audiencia Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Audiencia>

        protected override void Popular(Audiencia o, DataPack Dados)
        {

            o.ProcessoID = Dados.ObterDataInt("processoid");
            o.Data = Dados.ObterDataDate("data").SomenteData();
            o.Hora = Dados.ObterDataDate("data").ToString("HH:mm");
            o.RegistroID = Dados.ObterDataInt("audienciaid");

        }

        #endregion
    }
}
