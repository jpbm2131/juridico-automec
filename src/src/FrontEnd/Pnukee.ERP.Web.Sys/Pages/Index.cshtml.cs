using System;
using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Sys.Pages
{

    [PageTitle("Sistema ERP - Pnukee")]
    public class IndexModel : ERPPageLayout
    {
        //private readonly IHubContext<GlobalHub, IGlobalHubInterface> _Hub;


        //public void OnGet()
        //{
        //    _Hub.Clients.All.OnNovaAtividade("Teste");
        //}

        //public IndexModel(IHubContext<GlobalHub, IGlobalHubInterface> Hub, Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        //{
        //    _Hub = Hub;
        //}
        public IActionResult OnGet()
        {
            return null;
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
                Sistema.AppNome,
                "/",
                null,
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
