using System;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.WebControls;
using Pnukee.ERP.Web.WebControls.Form;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Contatos;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls
{
    public class ContatoInfoWebControl : WebControl
    {
        private readonly Proprietario _Proprietario;

        public bool ProprietarioAtualizado { get; set; }

        public ContatoInfoWebControl(Proprietario Proprietario) : base("div", "card c-contato-info js-contato-info")
        {
            _Proprietario = Proprietario;
            this.AddAttribute(new TagAttribute("data-registro-id", Proprietario.RegistroID.ToString()));
        }

        protected override void ContruirComponente()
        {

            this.Controls.Add(CriarCardHeader());

            var ShowCss = (_Proprietario.Status == StatusDeProprietario.PROCURANDO || _Proprietario.Status == StatusDeProprietario.ATUALIZADO) ? " show" : string.Empty;
            var DivCollapse = new WebControl("div", "collapse" + ShowCss);

            DivCollapse.Controls.Add(CriarCardBody());

            DivCollapse.Controls.Add(ObterGridHistorico());

            this.Controls.Add(DivCollapse);

        }

        private WebControl ObterGridHistorico()
        {
            var Tbl = new WebControl("table", "table");
            var TBodyMain = Tbl.Append("tbody");

            var TDCaptionProp = TBodyMain.Append("tr", "table-light").Append("td");
            TDCaptionProp.Append("i", "fa fa-user me-2");
            TDCaptionProp.InserirTexto("Proprietario");

            var TDGridProp = TBodyMain.Append("tr").Append("td", "p-0");
            TDGridProp.Controls.Add(new GridLogsWebControl<StatusDeProprietario>(_Proprietario.Logs));

            foreach (var Telefone in _Proprietario.Contatos.Telefones)
            {
                var HideClass = "d-none";
                var Logs = Telefone.Logs;

                if (Logs.SafeCount() > 0)
                {
                    HideClass = string.Empty;
                }

                var TDCaptionTel = TBodyMain.Append("tr", $"table-light {HideClass}").Append("td");
                TDCaptionTel.Append("i", "fa fa-phone me-2");
                TDCaptionTel.InserirTexto("Telefone " + ToTel(Telefone.Telefone));

                var TDGridFone = TBodyMain.Append("tr", HideClass).Append("td", "p-0");
                TDGridFone.Controls.Add(new GridLogsWebControl<StatusDeTelefoneDeProprietario>(Logs));

            }
            return Tbl;

        }

        private string ToTel(string Fone) => Telefone.TryParse(Fone).ToString(true, true);




        private WebControl CriarCardBody()
        {


            var CardBody = new WebControl("div", "card-body");

            CardBody.Controls.Add(new FormTextItemWebControl()
            {
                Value = _Proprietario.Nome,
                ColLabelQuant = "2",
                Caption = "Possível Proprietário:",
                CssClass = "js-nome-proprietario"
            });

            CardBody.Controls.Add(this.CriarFoneRows());


            return CardBody;

        }



        private WebControl CriarFoneRows()
        {

            var Div = new WebControl("div", "row");
            var Col = Div.Append("div", "col offset-2 d-flex");

            var Telefones = _Proprietario.Contatos.Telefones;

            foreach (var Fone in Telefones)
            {
                var FoneProcessado = ChecarSeFoneProcessado(Fone.Status);
                var DivFone = Col.Append("div", "js-fone-container telefone", new TagAttribute("data-registro-id", Fone.RegistroID.ToString()));
                DivFone.Append("span", FoneProcessado ? "riscado" : null).InserirTexto(Telefone.TryParse(Fone.Telefone).ToString(true, true));
                DivFone.Controls.Add(new ActionButtonsWebControl(
                        new ConfirmActionButton()
                        {
                            Disabled = FoneProcessado
                        },
                        new ActionButtonWebControl("fa fa-times text-danger", "invalidar", "Invalidar")
                        {
                            Disabled = FoneProcessado
                        }
                    )
                {
                    Tamanho = TamanhosActionButtons.MINI
                }
                );
            }

            return Div;

        }

        private bool ChecarSeFoneProcessado(StatusDeTelefoneDeProprietario FoneStatus)
        {
            switch (FoneStatus)
            {
                case StatusDeTelefoneDeProprietario.LISTADO:
                case StatusDeTelefoneDeProprietario.INDICADO:
                case StatusDeTelefoneDeProprietario.RETORNAR:
                case StatusDeTelefoneDeProprietario.ATUALIZADO:
                    return false;
                case StatusDeTelefoneDeProprietario.INVALIDO:
                case StatusDeTelefoneDeProprietario.PROPRIETARIO_CONTATADO:
                case StatusDeTelefoneDeProprietario.DESCARTADO:
                case StatusDeTelefoneDeProprietario.SEM_CONTATO:
                case StatusDeTelefoneDeProprietario.NAO_PROPRIETARIO:
                    return true;
                default:
                    throw new ArgumentOutOfRangeException(nameof(FoneStatus), FoneStatus, null);
            }
        }

        private WebControl CriarCardHeader()
        {

            var Div = new WebControl("div", "card-header d-flex align-items-center");
            var H6 = Div.Append("h6", "mb-0");
            H6.Append("i", "fa-solid fa-phone me-2");
            H6.InserirTexto("Dados da Convocação");

            var DivCollapse = Div.Append("div", "d-inline-flex ms-auto");
            DivCollapse.Append("a", "text-body", new TagAttribute("data-card-action", "collapse")).Append("i", "ph-caret-down");

            return Div;
        }
    }
}
