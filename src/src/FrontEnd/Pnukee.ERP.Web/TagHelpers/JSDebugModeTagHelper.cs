using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("jsdebugmode")]
    public class JSDebugModeTagHelper : TagHelper
    {
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {

            output.Reinitialize("", TagMode.StartTagOnly);

            var Mode = context.AllAttributes["mode"]?.Value.ToString();
            if (Mode == null || Mode.ToUpperInvariant() == "AUTO")
            {
#if DEBUG
                output.Content.AppendHtml("<script>window.DebugMode=true</script>");
#endif

                return;

            }

            if (Mode.ToUpperInvariant() == "ON" || Mode.ToString().ToUpperInvariant() == "TRUE")
            {
                output.Content.AppendHtml("<script>window.DebugMode=true</script>");
            }

        }
    }
}
