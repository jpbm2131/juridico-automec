using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Pages;

namespace Pnukee.ERP.Web.Sys.Code.Pages
{
    public abstract class SitePage : RawPage
    {
        protected SitePage(BundleTable Bundlers, IFrontConfigs JSConfigs) : base(Bundlers, JSConfigs)
        {

        }

    }
}
