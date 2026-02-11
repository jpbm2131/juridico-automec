using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.WebControls;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("laddabutton", TagStructure = TagStructure.NormalOrSelfClosing)]
    public class LaddaButtonTagHelper : TagHelperBase
    {
        public string Caption { get; set; }
        public string CorClass { get; set; }
        public string TamanhoClass { get; set; }
        public string IconClass { get; set; }
        public bool Disabled { get; set; }
        public string id { get; set; }
        public bool Oculto { get; set; }
        public string Link { get; set; }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.Reinitialize("", TagMode.StartTagOnly);

            var Item = new LaddaButtoWebControl()
            {
                Caption = this.Caption,
                CorClass = this.CorClass,
                TamanhoClass = this.TamanhoClass,
                Disabled = this.Disabled,
                IconClass = this.IconClass,
                ID = this.id,
                Oculto = this.Oculto,
                Link = this.Link
            };

            if (context.AllAttributes["class"]?.Value != null)
            {
                Item.CssClass = context.AllAttributes["class"].Value.ToString();
            }

            this.SetDataProps(context, Item);
            output.Content.SetHtmlContent(Item.Render());
        }

    }
}
