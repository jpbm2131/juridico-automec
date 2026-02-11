using Pnukee.ERP.Web.Modulos.Automec.Juridico.Models;
using Pnukee.ERP.Web.WebControls;

namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.WebControls
{
    public class AudienciasWebControl : WebControl
    {
        public AudienciasWebControl(Audiencia[] Audiencias) : base("table", "table table-sm mb-3 js-audiencias-grid")
        {
            this.Audiencias = Audiencias ?? Array.Empty<Audiencia>();
        }

        public Audiencia[] Audiencias { get; }
        public bool PermiteEdicao { get; set; }

        protected override void ContruirComponente()
        {

            var TBody = this.Append("tbody");

            foreach (var Audiencia in Audiencias)
            {
                var Tr = TBody.Append("tr", null, new TagAttribute("data-registro-id", Audiencia.RegistroID.ToString()));
                Tr.Append("td", "js-td-data").Append("span").InserirTexto(Audiencia.Data.ToString("d"));
                Tr.Append("td", "js-td-hora").Append("span").InserirTexto(Audiencia.Data.ToString("HH:mm"));

                if (PermiteEdicao)
                {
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
}
