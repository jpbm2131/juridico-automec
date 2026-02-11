using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;

namespace Pnukee.ERP.Web.Pages
{
    public class RawPage : PageModel
    {
        protected virtual void PreExecute(PageHandlerExecutingContext context)
        {

        }

        public RawPage(BundleTable Bundlers, IFrontConfigs JSConfigs)
        {
            this.Bundlers = Bundlers;
            this.FrontConfigs = JSConfigs;

        }

        public IFrontConfigs FrontConfigs { get; }


        public override void OnPageHandlerExecuting(PageHandlerExecutingContext context)
        {
            PreExecute(context);

            this.ViewData["title"] = "ERP - Pnukee";
            base.OnPageHandlerExecuting(context);
        }
        public BundleTable Bundlers { get; }
    }
}
