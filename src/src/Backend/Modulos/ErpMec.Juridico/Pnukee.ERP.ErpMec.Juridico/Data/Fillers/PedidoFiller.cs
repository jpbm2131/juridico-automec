using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class PedidoFiller : DataFiller<PedidoDeProcesso>
    {
        public PedidoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public PedidoFiller(DataPackSource DataPackSource, PedidoDeProcesso Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<PedidoDeProcesso>

        protected override void Popular(PedidoDeProcesso o, DataPack Dados)
        {
            o.RegistroID = Dados.ObterDataInt("pedidoid");
            o.ProcessoID = Dados.ObterDataInt("processoid");
            o.Pedido = Dados.ObterDataString("pedido");
        }

        #endregion
    }
}
