using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Modulos.Recall.Areas.Recall.Pages
{
    public class OperacionalModel : ERPPageLayout
    {
        public void OnGet()
        {
        }

        public OperacionalModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }

        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return true;//  Sessao.ChecarPermissao("recall-operar");
        }

        #endregion

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Seleção de Recall", "Recall/Operacional", "fa-light fa-car-on", null));
        }

        protected override Guid ObterMenuID()
        {
            return new Guid("46511529-5a55-4bdd-875a-d719dcae365d");
        }

        #endregion
    }
}
