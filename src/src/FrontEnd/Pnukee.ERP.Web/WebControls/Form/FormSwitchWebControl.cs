using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls.Form
{
    public class FormSwitchWebControl : FormInputItemWebControl
    {


        public FormSwitchWebControl() : base("checkbox")
        {

        }

        public bool Checked { get; set; }


        protected override void ContruirComponente()
        {
            var LblQuant = ObterColQuantClasses(this.ColLabelQuant);
            var TxtID = this.FormID.IsNullOrEmpty() ? Guid.NewGuid().ToString() : this.FormID;
            var InputQuant = ObterColQuantClasses(this.ColTextQuant);

            this.AddClass("row");
            if (!DisableMarginBottom)
            {
                this.AddClass("mb-3");
            }
            this.Append("label", $"{LblQuant} col-form-label", new TagAttribute("for", TxtID)).InserirTexto(this.Caption);

            var InputContainer = this.Append("div", InputQuant + " switchery-container");
            var CheckBox = InputContainer.Append("input", "js-switch", new[] {
                new TagAttribute("id", TxtID),
                new TagAttribute("type", "checkbox")
            });



            if (!this.ValidatorNome.IsNullOrEmpty())
            {
                CheckBox.AddAttribute(new TagAttribute("data-validator", this.ValidatorNome));
            }



            if (this.Checked)
            {
                CheckBox.AddAttribute("checked", "checked");
            }

            if (this.Requerido)
            {
                CheckBox.AddAttribute(new TagAttribute("required", "required"));
            }

            if (this.ReadOnly)
            {
                CheckBox.AddAttribute(new TagAttribute("readonly", "readonly"));
            }

            foreach (var Attr in _AttrsBuffer)
            {
                CheckBox.AddAttribute(Attr);
            }
        }
    }
}
