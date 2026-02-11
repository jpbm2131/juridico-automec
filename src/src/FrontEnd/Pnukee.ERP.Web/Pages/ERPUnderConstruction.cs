using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;

namespace Pnukee.ERP.Web.Pages
{


    public abstract class ERPUnderConstruction : ERPPageLayout
    {
        protected ERPUnderConstruction(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }


    }

}
