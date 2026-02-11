using Pnukee.ERP.Web.Helpers;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Models.Sistema;
using Pnukee.ERP.Web.WebControls;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Pages;

public class LayoutPageHtmlModel
{

    public LayoutPageHtmlModel(
        ERPPage Page,
        ISessao Sessao,
        ChatNotifyWebControl ChatNoty,
        ActivityNotifyWebControl AtividadesNoty,
        MenuItem[] MenuItens,
        SimpleHeaderWebControl Header)
    {
        if (Page == null) throw new ArgumentNullException(nameof(Page));
        if (MenuItens == null) MenuItens = Array.Empty<MenuItem>();
        if (Header == null) throw new ArgumentNullException(nameof(Header));

        this.UserInfoMenu = new UserInfoMenuWebControl(Sessao, Page).Html;
        this.ChatNotify = ChatNoty ?? throw new ArgumentNullException(nameof(ChatNoty));
        this.ActivityNoty = AtividadesNoty ?? throw new ArgumentNullException(nameof(AtividadesNoty));

        var ControladorDeMenus = new ControladorDeMenus(MenuItens, (Sessao)Sessao);
        this.MenuItens = ControladorDeMenus.ObterMenus();
        this.Header = Header;

    }
    public string UserInfoMenu { get; }
    public ChatNotifyWebControl ChatNotify { get; }
    public ActivityNotifyWebControl ActivityNoty { get; }
    public MenuItem[] MenuItens { get; }
    public SimpleHeaderWebControl Header { get; set; }
}