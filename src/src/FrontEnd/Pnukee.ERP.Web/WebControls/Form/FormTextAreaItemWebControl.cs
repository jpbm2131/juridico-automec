using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls.Form
{
    public class FormTextAreaItemWebControl : FormInputItemWebControl, IAttributeContainer
    {
        public FormTextAreaItemWebControl() : base("textarea")
        {
        }

        private readonly List<TagAttribute> _AttrsBuffer = new List<TagAttribute>();

        public int TextAreaCols { get; set; }
        public int TextAreaRows { get; set; }
        public bool Resisable { get; set; }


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
            var TextArea = InputContainer.Append("textarea", "form-control", new[] {
                new TagAttribute("id", TxtID)
            });

            if (!this.Resisable)
            {
                TextArea.AddClass("no-resize");
            }

            if (this.TextAreaCols > 0)
            {
                TextArea.AddAttribute(new TagAttribute("cols", this.TextAreaCols.ToString()));
            }

            if (this.TextAreaRows > 0)
            {
                TextArea.AddAttribute(new TagAttribute("rows", this.TextAreaRows.ToString()));
            }

            if (!this.ValidatorNome.IsNullOrEmpty())
            {
                TextArea.AddAttribute(new TagAttribute("data-validator", this.ValidatorNome));
            }


            if (!this.Placeholder.IsNullOrEmpty())
            {
                TextArea.AddAttribute(new TagAttribute("placeholder", this.Placeholder));
            }


            if (!this.Value.IsNullOrEmpty())
            {
                TextArea.InserirTexto(this.Value);
            }

            if (this.Requerido)
            {
                TextArea.AddAttribute(new TagAttribute("required", "required"));
            }

            if (this.ReadOnly)
            {
                TextArea.AddAttribute(new TagAttribute("readonly", "readonly"));
            }

            foreach (var Attr in _AttrsBuffer)
            {
                TextArea.AddAttribute(Attr);
            }
        }

        public void SetAttribute(string Nome, string Value)
        {
            this.SetAttribute(new TagAttribute(Nome, Value));
        }

        public void SetAttribute(TagAttribute Attribute)
        {
            _AttrsBuffer.Add(Attribute);
        }


        public FormTextAreaItemWebControl(string InputType) : base(InputType)
        {
        }
    }
}
