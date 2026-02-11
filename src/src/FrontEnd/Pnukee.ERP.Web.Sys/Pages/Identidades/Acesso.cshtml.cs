using System;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Sys.Pages.Identidades
{
    public class AcessoModel : ERPPageLayout
    {
        public void OnGet()
        {
        }

        public AcessoModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }

        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return Sessao.ChecarPermissao("Monitorar Operadores");
        }

        #endregion

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams(
                "Gerenciamento de Acesso de Operador",
                "Operadores/Gerenciar/Acesso",
                "fa-light fa-plug",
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
