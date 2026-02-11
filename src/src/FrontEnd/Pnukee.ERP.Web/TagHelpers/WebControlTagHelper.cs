using System.Text;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("webcontrol", TagStructure = TagStructure.NormalOrSelfClosing)]
    public class WebControlTagHelper : TagHelperBase
    {
        public WebControl webcontrol { get; set; }
        public WebControl[] webcontrols { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {

            output.Reinitialize("", TagMode.StartTagOnly);

            if (this.webcontrol == null && this.webcontrols is null)
            {
#if DEBUG
                output.Content.AppendHtml("<!-- NulReference para renderizar WebControl -->");
#endif

                return;
            }

            var SB = new StringBuilder();
            if (this.webcontrol is not null)
            {
                this.webcontrol.CssClass = this.CssClass;
                if (context.AllAttributes["id"] is not null)
                {
                    this.webcontrol.ID = context.AllAttributes["id"].Value.ToString();
                }

                SB.Append(this.webcontrol.Html.Ou(string.Empty));
            }

            if (this.webcontrols.SafeCount() > 0)
            {
                foreach (var webControlitem in this.webcontrols)
                {
                    if (webControlitem is not null)
                    {
                        webControlitem.CssClass = this.CssClass;
                        SB.Append(webControlitem.Html.Ou(string.Empty));
                    }

                }
            }

            output.Content.SetHtmlContent(SB.ToString());

        }
    }
}
