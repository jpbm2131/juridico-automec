using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls.Form
{
    public class FormSwitchMiniWebControl : FormInputItemWebControl, IAttributeContainer
    {
        private readonly List<TagAttribute> _AttrsBuffer = new List<TagAttribute>();

        public FormSwitchMiniWebControl() : base("checkbox")
        {

        }

        public bool Checked { get; set; }


        protected override void ContruirComponente()
        {
            var LblQuant = ObterColQuantClasses(this.ColLabelQuant);
            var TxtID = this.FormID.IsNullOrEmpty() ? Guid.NewGuid().ToString() : this.FormID;
            var InputQuant = ObterColQuantClasses(this.ColTextQuant);

            this.AddClass("row align-items-center");
            this.Append("label", $"{LblQuant} col-form-label", new TagAttribute("for", TxtID)).InserirTexto(this.Caption);

            var InputContainer = this.Append("div", InputQuant + " form-check form-check-inline form-switch");
            var CheckBox = InputContainer.Append("input", "form-check-input", new[] {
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
