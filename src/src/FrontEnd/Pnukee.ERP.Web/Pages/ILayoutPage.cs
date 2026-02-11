using Pnukee.ERP.Web.Models.Acesso;

namespace Pnukee.ERP.Web.Pages;

public interface ILayoutPage
{
    public LayoutPageHtmlModel Html { get; }
    public Sessao Sessao { get; }
}