using Pnukee.ERP.Web.Modulos.Automec.Juridico.Models;
using Pnukee.ERP.Web.WebControls;

namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.WebControls
{
    public class PedidosWebControl : WebControl
    {

        public PedidosWebControl(PedidoDeProcesso[] Pedidos) : base("table", "table table-sm mb-3 js-pedidos-grid")
        {
            this.Pedidos = Pedidos ?? Array.Empty<PedidoDeProcesso>();
        }

        public PedidoDeProcesso[] Pedidos { get; }

        protected override void ContruirComponente()
        {

            var TBody = this.Append("tbody");

            foreach (var Pedido in Pedidos)
            {
                var Tr = TBody.Append("tr", null, new TagAttribute("data-registro-id", Pedido.RegistroID.ToString()));
                Tr.Append("td", "js-td-pedido").Append("span").InserirTexto(Pedido.Pedido);

                var DivActionsWrap = Tr.Append("td", "td-actions").Append("div", "d-flex");

                DivActionsWrap.Append("div", "separador");
                var DivActions = DivActionsWrap.Append("div", "action-buttons action-buttons-mini js-row-actions");

                DivActions.Append("i", "action-button fa-solid fa-pencil js-act-edit js-action-button", new TagAttribute[]
                {
                    new TagAttribute("title", "Editar"),
                    new TagAttribute("data-action", "edit")
                });

                DivActions.Append("i", "action-button fa-solid fa-trash text-danger js-act-delete js-action-button", new TagAttribute[]
                {
                    new TagAttribute("title", "Excluir"),
                    new TagAttribute("data-action", "delete")
                });
            }

        }

    }
}
