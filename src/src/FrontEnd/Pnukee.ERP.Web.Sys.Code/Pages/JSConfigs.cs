using Pnukee.ERP.Web.Configs;

namespace Pnukee.ERP.Web.Sys.Code.Pages
{
    public class JSConfigs : IFrontConfigs
    {
        public string ApiUrl { get; }

        #region Implementation of IFrontConfigs

        public JSConfigs(string APPNome, string APIUrl)
        {
            this.AppNome = APPNome;
            this.APIUrl = APIUrl;
        }

        public string Token { get; set; }
        public string APIUrl { get; set; }
        public string AppNome { get; }

        #endregion
    }
}
