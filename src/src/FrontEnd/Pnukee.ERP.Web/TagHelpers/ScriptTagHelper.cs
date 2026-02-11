using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("serverscript")]

    public class ScriptTagHelper : TagHelper
    {

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.Reinitialize("script", TagMode.StartTagAndEndTag);
            output.Content.SetHtmlContent(new LiteralWebControl(this.Script).Render());

        }

        public string Script { get; set; }
    }
}
