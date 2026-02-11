using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls.Searcher;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("searchcontrol")]
    public class SearchControlTagHelper : TagHelper
    {
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.Reinitialize("", TagMode.StartTagAndEndTag);
            output.Content.SetHtmlContent(new SearcherWebControl().Render());
            //output.TagMode = TagMode.StartTagAndEndTag;
        }
    }
}
