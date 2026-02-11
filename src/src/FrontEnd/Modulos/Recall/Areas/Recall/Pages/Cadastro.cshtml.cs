using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Modulos.Recall.Areas.Recall.Pages
{
    public class CadastroModel : ERPPageLayout
    {
        public void OnGet()
        {

        }

        public CadastroModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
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
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Cadastrar Recall", "Recall/Cadastro/", "fa-light fa-car-wrench", null));
        }

        protected override Guid ObterMenuID()
        {
            return new Guid("220761c7-8049-46bd-b71d-a017eaf7023d");
        }

        #endregion
    }
}