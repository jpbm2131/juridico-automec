using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class ObservacaoDeConvocacaoFiller : DataFiller<ObservacaoDeConvocacao>
    {
        public ObservacaoDeConvocacaoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public ObservacaoDeConvocacaoFiller(DataPackSource DataPackSource, ObservacaoDeConvocacao Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<ObservacaoDeConvocacao>

        protected override void Popular(ObservacaoDeConvocacao o, DataPack Dados)
        {

            o.RegistroID = Dados.ObterDataInt("observacaoid");
            o.RefIDs.ConvocacaoID = Dados.ObterDataInt("convocacaoid");
            o.RefIDs.OperadorID = Dados.ObterDataInt("operadorid");
            o.Observacao = Dados.ObterDataString("observacao");
            o.Data = Dados.ObterDataDate("data");

        }

        #endregion
    }
}
