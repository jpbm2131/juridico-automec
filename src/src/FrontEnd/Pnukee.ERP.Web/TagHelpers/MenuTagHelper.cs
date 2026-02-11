using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Models.Sistema;
using Pnukee.ERP.Web.WebControls.MainMenu;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("mainmenu")]
    public class MenuTagHelper : TagHelper
    {
        public ISessao Sessao { get; set; }
        public MenuItem[] MenuItems { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {

            output.Reinitialize("", TagMode.StartTagOnly);


            if (this.MenuItems.SafeCount() == 0)
            {
                output.Content.AppendHtml("<!-- A tag MainMenu precisa do  atributo 'menu-items' -->");
                return;
            }

            if (this.Sessao == null)
            {
                output.Content.AppendHtml("<!-- Sessão Indisponível para renderizar o menu -->");
                return;
            }

            var Menu = new MainMenuWebControl(this.MenuItems);
            output.Content.SetHtmlContent(Menu.Html);

        }
    }
}
