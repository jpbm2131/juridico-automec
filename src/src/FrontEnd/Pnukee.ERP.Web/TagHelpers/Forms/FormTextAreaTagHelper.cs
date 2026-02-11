using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls.Form;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("formtextarea")]
    public class FormTextAreaTagHelper : FieldTagHelper
    {

        public int TextAreaRows { get; set; }

        public int TextAreaCols { get; set; }
        public bool NoResize { get; set; }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.Reinitialize("", TagMode.StartTagOnly);

            var Item = new FormTextAreaItemWebControl()
            {
                CssClass = this.CssClass,
                Caption = this.Caption,
                FormID = this.FormID,
                ColLabelQuant = this.ColLabelQuant,
                ColTextQuant = this.ColTextQuant,
                ValidatorNome = this.ValidatorNome,
                Value = this.Value,
                Placeholder = this.Placeholder,
                TextAreaCols = this.TextAreaCols,
                TextAreaRows = this.TextAreaRows,
                Resisable = !this.NoResize,
                Requerido = this.CBool(context.AllAttributes["required"]?.Value),
                ReadOnly = this.CBool(context.AllAttributes["readonly"]?.Value),
                DisableMarginBottom = this.CBool(this.DisableMarginBottom)
            };

            output.Content.SetHtmlContent(Item.Render());
        }





    }
}
