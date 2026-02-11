using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls.Form
{
    public class FormSelectWebControl : FormInputItemWebControl, IAttributeContainer
    {
        public FormSelectWebControl() : base("select")
        {

        }
        private readonly List<TagAttribute> _AttrsBuffer = new List<TagAttribute>();
        private string _HtmlContent = string.Empty;


        public string PlaceHolder { get; set; }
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

            var InputContainer = this.Append("div", InputQuant);
            var Input = InputContainer.Append("select", "form-control", new[]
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

            if (!_HtmlContent.IsNullOrEmpty())
            {
                Input.Controls.Add(new LiteralWebControl(_HtmlContent));
            }

            if (!this.PlaceHolder.IsNullOrEmpty())
            {
                Input.AddAttribute("data-placeholder", this.PlaceHolder);
            }

            foreach (var Attr in _AttrsBuffer)
            {
                Input.AddAttribute(Attr);
            }
        }

        protected string ObterHtmlContent()
        {
            return _HtmlContent;
        }

        protected TagAttribute[] ObterAttributes()
        {
            return _AttrsBuffer.ToArray();
        }

        public void AppendHtml(string Content)
        {

            _HtmlContent += Content;

        }


        public new void SetAttribute(TagAttribute Attribute)
        {
            _AttrsBuffer.Add(Attribute);
        }

        public FormSelectWebControl(string InputType) : base(InputType)
        {
        }
    }
}
