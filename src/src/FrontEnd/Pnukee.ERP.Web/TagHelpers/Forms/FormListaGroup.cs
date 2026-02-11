using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("formlistagroup", ParentTag = "formlista")]
    public class FormListaGroup : TagHelperBase
    {
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var content = "<!-- ListaGroup -->" + output.GetChildContentAsync().Result.GetContent() + "<!-- /ListaGroup -->";

            output.Reinitialize("", TagMode.StartTagOnly);
            output.Content.SetHtmlContent(content);

            if (context.Items.ContainsKey(typeof(FormListaContext)))
            {
                ((FormListaContext)context.Items[typeof(FormListaContext)]).ButtonsHtml = content;
            }
        }

    }
}
