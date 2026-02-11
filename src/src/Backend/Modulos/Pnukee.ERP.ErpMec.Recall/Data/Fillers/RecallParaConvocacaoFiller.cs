using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class RecallParaConvocacaoFiller : DataFiller<RecallParaConvocacao>
    {
        public RecallParaConvocacaoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public RecallParaConvocacaoFiller(DataPackSource DataPackSource, RecallParaConvocacao Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<RecallGridItem>

        protected override void Popular(RecallParaConvocacao o, DataPack Dados)
        {

            o.RegistroID = Dados.ObterDataInt("recallid");
            o.ClienteID = Dados.ObterDataInt("_clienteid");
            o.Codigo = Dados.ObterDataString("codigo");
            o.Motivo = Dados.ObterDataString("motivo");
            o.DataCadastro = Dados.ObterDataDate("datacadastro");
            o.QuantVeiculos = Dados.ObterDataInt("quant_veiculos");

        }

        #endregion
    }
}
