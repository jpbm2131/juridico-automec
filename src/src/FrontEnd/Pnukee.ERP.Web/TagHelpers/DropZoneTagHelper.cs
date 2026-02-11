using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("dropzone", TagStructure = TagStructure.NormalOrSelfClosing)]
    public class DropZoneTagHelper : TagHelperBase
    {
        public DropZoneModes Mode { get; set; }
        public string id { get; set; }
        public string Mensagem { get; set; }
        public bool PermitirMultiplos { get; set; }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {

            output.Reinitialize("", TagMode.StartTagAndEndTag);

            var Item = new DropZoneWebControl()
            {
                Mode = this.Mode,
                PermiteMultiplos = PermitirMultiplos,
            };

            if (!Mensagem.IsNullOrEmpty())
            {
                Item.Mensagem = Mensagem;
            }

            if (!this.id.IsNullOrEmpty())
            {
                Item.ID = this.id;
            }

            output.Content.SetHtmlContent(Item.Render());


        }
    }
}
