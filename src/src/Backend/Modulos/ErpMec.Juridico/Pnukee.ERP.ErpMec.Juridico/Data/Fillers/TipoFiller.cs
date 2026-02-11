using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class TipoFiller : DataFiller<Tipo>
    {
        public TipoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public TipoFiller(DataPackSource DataPackSource, Tipo Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Probabilidade>

        protected override void Popular(Tipo o, DataPack Dados)
        {
            o.TagFgColor = Dados.ObterDataString("tagfgcolor");
            o.TagBgColor = Dados.ObterDataString("tagbgcolor");
            o.Nome = Dados.ObterDataString("tipo");
            o.RegistroID = Dados.ObterDataInt("tipoid");
            o.ClienteID = Dados.ObterDataInt("_clienteid");

        }

        #endregion
    }
}
