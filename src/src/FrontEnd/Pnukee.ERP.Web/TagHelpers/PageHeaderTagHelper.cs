using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("pageheader")]
    public class PageHeaderTagHelper : TagHelper
    {
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var Attrs = context.AllAttributes;

            output.Reinitialize("div", TagMode.StartTagAndEndTag);
            output.Attributes.Add("class", "page-title");
            var H4 = new WebControl("h4");
            if (Attrs["icon-class"] != null)
            {
                H4.Append("i", Attrs["icon-class"].Value.ToString() + " mr-2");
            }

            H4.InserirTexto(Attrs["titulo"].Value.ToString() ?? string.Empty);

            output.Content.SetHtmlContent(H4.Render());

        }
    }
}
