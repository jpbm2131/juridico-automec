using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("infosnippet")]
    public class InfoSnippetTagHelper : TagHelperBase
    {
        public string Caption { get; set; }
        public string Texto { get; set; }
        public bool Horizontal { get; set; }
        public string IconClass { get; set; }
        public string Cssclass { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.Reinitialize("", TagMode.StartTagOnly);

            if (this.Caption.IsNullOrEmpty())
            {
                output.Content.AppendHtml("<!-- A propriedade caption não foi definida para o InfoSnippet -->");
                return;
            }

            var WebCtn = new InfoWebControl(this.IconClass, this.Caption, this.Texto)
            {
                Horizontal = this.Horizontal
            };

            WebCtn.AddClass(Cssclass);

            output.Content.SetHtmlContent(WebCtn.Render());

        }
    }
}
