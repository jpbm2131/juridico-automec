using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls.Form
{
    public class FormSelectListaWebControl : FormSelectWebControl
    {
        private readonly string _ButtonsHtml;

        public FormSelectListaWebControl(string ButtonsHtml)
        {
            _ButtonsHtml = ButtonsHtml;
        }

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

            var InputContainer = new WebControl("div", InputQuant);
            var Input = new WebControl("select", "form-control", new[]
            {
                new TagAttribute("id", TxtID)
            });


            if (!this.ValidatorNome.IsNullOrEmpty())
            {
                Input.AddAttribute(new TagAttribute("data-validator", this.ValidatorNome));
            }

            if (!this.Value.IsNullOrEmpty())
            {
                Input.AddAttribute(new TagAttribute("value", this.Value));
            }

            if (this.Requerido)
            {
                Input.AddAttribute(new TagAttribute("required", "required"));
            }

            if (this.ReadOnly)
            {
                Input.AddAttribute(new TagAttribute("readonly", "readonly"));
                Input.AddAttribute(new TagAttribute("data-readonly", "true"));
            }


            if (!this.ObterHtmlContent().IsNullOrEmpty())
            {
                Input.Controls.Add(new LiteralWebControl(this.ObterHtmlContent()));
            }

            if (!this.PlaceHolder.IsNullOrEmpty())
            {
                Input.AddAttribute("data-placeholder", this.PlaceHolder);
            }

            foreach (var Attr in this.ObterAttributes())
            {
                Input.AddAttribute(Attr);
            }


            if (!_ButtonsHtml.IsNullOrEmpty())
            {
                InputContainer.Controls.Add(new FormListaWebControl(_ButtonsHtml, Input));
            } else
            {
                InputContainer.Controls.Add(Input);
            }

            this.Controls.Add(InputContainer);

        }


    }
}
