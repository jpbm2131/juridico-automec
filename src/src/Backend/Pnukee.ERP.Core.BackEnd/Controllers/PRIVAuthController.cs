using Pnukee.ERP.Interfaces.Kernel;

namespace Pnukee.ERP.Core.BackEnd.Controllers
{
    public abstract class PRIVAuthController : SistemaController
    {

        protected PRIVAuthController(ISistema Sistema) : base(Sistema)
        {
        }

    }
}
