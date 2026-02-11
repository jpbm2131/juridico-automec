using Pnukee.ERP.Core.BackEnd.Controllers;
using Pnukee.ERP.ErpMec.Recall.Aplicacao;
using Pnukee.ERP.Interfaces.Kernel;

namespace Pnukee.ERP.ErpMec.Recall.Controllers
{
    public abstract class RecallAuthControllerBase : APIAuthController
    {
        private RecallAPP _APP;

        protected RecallAuthControllerBase(ISistema Sistema) : base(Sistema)
        {
        }

        internal RecallAPP APP => _APP ??= new RecallAPP(Sistema, new RecallService(Sistema));

    }
}
