using Microsoft.Extensions.Logging;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Pages;

namespace Pnukee.ERP.Web.Sys.Pages.Auth
{
    public class LoginModel : ERPPage
    {

        public LoginModel(Sistema.Sistema Sistema, BundleTable Bundlers, ILoggerFactory LogFactory, IFrontConfigs JSConfigs) : base(Sistema, Bundlers, JSConfigs)
        {
            this.APPNome = Sistema.AppNome;
        }

        public void OnGet()
        {



        }

        public string APPNome { get; set; }
    }
}
