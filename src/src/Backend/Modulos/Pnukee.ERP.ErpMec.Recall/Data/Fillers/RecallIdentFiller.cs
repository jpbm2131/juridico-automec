using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    public class RecallIdentFiller : DataFiller<DTOs.RecallIdent>
    {
        public RecallIdentFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public RecallIdentFiller(DataPackSource DataPackSource, DTOs.RecallIdent Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Recall>

        protected override void Popular(DTOs.RecallIdent o, DataPack Dados)
        {
            o.RegistroID = Dados.ObterDataInt("recallid");
            o.ClienteID = Dados.ObterDataInt("_clienteid");
            o.Motivo = Dados.ObterDataString("motivo");
            o.Codigo = Dados.ObterDataString("codigo");
        }

        #endregion
    }
}
