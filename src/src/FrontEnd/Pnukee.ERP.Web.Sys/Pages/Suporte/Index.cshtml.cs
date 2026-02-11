using System;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Sys.Pages.Suporte
{
    public class IndexModel : ERPUnderConstruction
    {
        public void OnGet()
        {
        }

        public IndexModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }

        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return true;
        }

        #endregion

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams(
                "Suporte",
                "Suporte",
                "ph-bug",
                MapHelp("/")
            ));
        }
        protected override Guid ObterMenuID()
        {
            return Guid.Empty;
        }

        #endregion
    }
}
