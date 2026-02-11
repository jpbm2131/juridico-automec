using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls.Form;

namespace Pnukee.ERP.Web.TagHelpers
{

    [HtmlTargetElement("formtextitem", TagStructure = TagStructure.NormalOrSelfClosing)]
    public class FormTextItemTagHelper : FieldTagHelper
    {


        public int MaxLength { get; set; }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.Reinitialize("", TagMode.StartTagOnly);

            var Item = new FormTextItemWebControl()
            {
                CssClass = this.CssClass,
                Caption = this.Caption,
                FormID = this.FormID,
                ColLabelQuant = this.ColLabelQuant,
                ColTextQuant = this.ColTextQuant,
                ValidatorNome = this.ValidatorNome,
                Value = this.Value,
                Placeholder = this.Placeholder,
                Requerido = this.CBool(context.AllAttributes["required"]?.Value),
                ReadOnly = this.CBool(context.AllAttributes["readonly"]?.Value),
                MaxLength = this.MaxLength,
                DisableMarginBottom = this.CBool(this.DisableMarginBottom)

            };

            this.SetDataProps(context, Item);
            output.Content.SetHtmlContent(Item.Render());
        }
    }
}
