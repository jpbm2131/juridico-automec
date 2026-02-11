using System;
using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Sys.Pages.RoadMap
{
    public class IndexModel : ERPUnderConstruction
    {
        public IActionResult OnGet()
        {
            return Redirect("/juridico");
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
                "Guia de Utilização",
                "/RoadMap",
                "fa-regular fa-route",
                null
            ));
        }

        protected override Guid ObterMenuID()
        {
            return Guid.Empty;
        }

        #endregion
    }
}
