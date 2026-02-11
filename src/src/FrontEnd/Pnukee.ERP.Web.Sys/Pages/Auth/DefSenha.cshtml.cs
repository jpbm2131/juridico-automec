using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;

namespace Pnukee.ERP.Web.Sys.Pages.Auth
{
    public class DefSenhaModel : ERPPageAuth
    {
        public DefSenhaModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs) : base(Sistema, Bundlers, Sessao, JSConfigs)
        {

            this.HomePage = ((Sessao)Sessao).HomePage;
        }

        public string HomePage { get; set; }

        public void OnGet()
        {


        }

        public string APPNome { get; set; }

        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return true;
        }

        #endregion
    }
}
