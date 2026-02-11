using Pnukee.ERP.Web.Modulos.Automec.Juridico.Models;
using Pnukee.ERP.Web.WebControls;

namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.WebControls
{
    public class PartesWebControl : WebControl
    {
        public PartesWebControl(ParteDeProcesso[] Partes) : base("table", "table table-sm mb-3 js-table-polo-grid")
        {
            this.Partes = Partes;
        }

        public ParteDeProcesso[] Partes { get; }

        protected override void ContruirComponente()
        {

            var TBody = this.Append("tbody");

            foreach (var Parte in Partes)
            {
                var Tr = TBody.Append("tr", null, new TagAttribute("data-registro-id", Parte.RegistroID.ToString()));
                Tr.Append("td", "js-td-nome").Append("span").InserirTexto(Parte.Nome);
                Tr.Append("td", "js-td-polo td-polo", new TagAttribute("data-polo-ativo", Parte.PoloPassivo ? "0" : "1")).Append("span").InserirTexto(Parte.PoloPassivo ? "Polo Passivo" : "Polo Ativo");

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
