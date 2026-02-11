using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls.Form;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.TagHelpers
{

    [HtmlTargetElement("formselect")]
    [RestrictChildren("option")]
    public class FormSelectTagHelper : FieldTagHelper
    {

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var content = output.GetChildContentAsync().Result.GetContent();

            output.Reinitialize("", TagMode.StartTagOnly);

            var Item = new FormSelectWebControl()
            {
                CssClass = this.CssClass,
                Caption = this.Caption,
                FormID = this.FormID,
                ColLabelQuant = this.ColLabelQuant,
                ColTextQuant = this.ColTextQuant,
                ValidatorNome = this.ValidatorNome,
                Value = this.Value,
                PlaceHolder = this.Placeholder,
                Requerido = this.CBool(context.AllAttributes["required"]?.Value),
                ReadOnly = this.CBool(context.AllAttributes["readonly"]?.Value),
                DisableMarginBottom = this.CBool(this.DisableMarginBottom)
            };

            if (!content.SuperTrim().IsNullOrEmpty())
            {
                Item.AppendHtml(content);
            }

            output.Content.SetHtmlContent(Item.Render());

        }



    }
}
