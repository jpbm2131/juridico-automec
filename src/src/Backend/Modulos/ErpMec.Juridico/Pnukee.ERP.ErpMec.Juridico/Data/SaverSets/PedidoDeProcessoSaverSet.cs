using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Juridico.Data.SaverSets
{
    internal class PedidoDeProcessoSaverSet : SaverSet<PedidoDeProcesso>
    {
        public PedidoDeProcessoSaverSet(PedidoDeProcesso Pedido) : base(Pedido)
        {
        }

        #region Overrides of SaverSet<PedidoDeProcesso>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("juridico_pedidos", "pedidoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("processoid", o.ProcessoID, BDDataTypes.SMALLINT);
            SP.Campos.Adicionar("pedido", o.Pedido, BDDataTypes.STRING, 1024);

            return SP;


        }

        #endregion
    }
}
