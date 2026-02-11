using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls.Form;

namespace Pnukee.ERP.Web.TagHelpers
{

    [HtmlTargetElement("formhoraitem")]
    public class FormHoraItemTagHelper : FieldTagHelper
    {

        public DateTime Min { get; set; }
        public DateTime Max { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.Reinitialize("", TagMode.StartTagOnly);

            var Item = new FormHoraItemWebControl()
            {
                CssClass = this.CssClass,
                Caption = Caption,
                FormID = FormID,
                ColLabelQuant = ColLabelQuant,
                ColTextQuant = ColTextQuant,
                ValidatorNome = ValidatorNome,
                Value = Value,
                Placeholder = Placeholder,
                Requerido = CBool(context.AllAttributes["required"]?.Value),
                ReadOnly = CBool(context.AllAttributes["readonly"]?.Value),
                Min = this.Min,
                Max = this.Max,
                DisableMarginBottom = this.CBool(this.DisableMarginBottom)

            };

            SetDataProps(context, Item);
            output.Content.SetHtmlContent(Item.Render());
        }
    }
}
