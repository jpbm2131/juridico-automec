using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls.Form;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("formswitch")]
    public class FormSwitch : FieldTagHelper
    {
        public bool Checked { get; set; }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.Reinitialize("", TagMode.StartTagOnly);

            var Item = new FormSwitchWebControl()
            {
                CssClass = this.CssClass,
                Caption = this.Caption,
                FormID = this.FormID,
                ColLabelQuant = this.ColLabelQuant,
                ColTextQuant = this.ColTextQuant,
                ValidatorNome = this.ValidatorNome,
                Checked = this.Checked,
                Requerido = this.CBool(context.AllAttributes["required"]?.Value),
                ReadOnly = this.CBool(context.AllAttributes["readonly"]?.Value),
                DisableMarginBottom = this.CBool(this.DisableMarginBottom)
            };

            this.SetDataProps(context, Item);
            output.Content.SetHtmlContent(Item.Render());
        }
    }
}