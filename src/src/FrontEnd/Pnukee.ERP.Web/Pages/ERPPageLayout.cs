using Microsoft.AspNetCore.Mvc.Filters;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.WebControls;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Pages
{
    public abstract class ERPPageLayout : ERPPageAuth, ILayoutPage
    {


        private readonly IMenuCache _MenuCache;

        protected ERPPageLayout(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs)
        {
            _MenuCache = MenuCache;


        }

        protected override void OnSessaoReady(PageHandlerExecutingContext context)
        {

            this.Html = new LayoutPageHtmlModel(
                this,
                this.Sessao,
                CarregarNotificacoesDeChat(),
                CarregarNotificacoesDeActivities(),
                _MenuCache.ObterMenus(),
                ObterHeaderControl());

            var MenuID = this.ObterMenuID();
            if (!MenuID.Equals(Guid.Empty))
            {
                this.Response.Cookies.Append("mnusel", MenuID.ToString());
            } else
            {
                this.Response.Cookies.Delete("mnusel");
            }

            if (this.Sessao.RequerTrocaDeSenha)
            {
                Response.Redirect("/auth/defsenha");
            }

        }

        protected abstract SimpleHeaderWebControl ObterHeaderControl();

        protected abstract Guid ObterMenuID();

        private ActivityNotifyWebControl CarregarNotificacoesDeActivities()
        {
            return new ActivityNotifyWebControl();
        }

        private ChatNotifyWebControl CarregarNotificacoesDeChat()
        {
            return new ChatNotifyWebControl();

        }

        #region Implementation of ILayoutPage

        public LayoutPageHtmlModel Html { get; private set; }

        #endregion
    }
}
