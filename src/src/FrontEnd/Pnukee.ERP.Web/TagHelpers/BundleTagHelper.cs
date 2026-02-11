using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.Bundlers;

namespace Pnukee.ERP.Web.TagHelpers
{

    [HtmlTargetElement("bundle")]
    public class BundleTagHelper : TagHelper
    {
        private BundleTable BundleTable { get; }

        public BundleTagHelper(BundleTable BundleTable)
        {
            this.BundleTable = BundleTable;
        }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.Reinitialize("", TagMode.StartTagOnly);

            var Nome = context.AllAttributes["name"]?.Value.ToString();
            if (Nome == null)
            {
                output.Content.AppendHtml("<!-- A tag Bundle precisa de um atributo 'name' -->");
                return;
            }

            output.Content.SetHtmlContent(this.BundleTable.RenderBundle(Nome));

        }
    }
}
