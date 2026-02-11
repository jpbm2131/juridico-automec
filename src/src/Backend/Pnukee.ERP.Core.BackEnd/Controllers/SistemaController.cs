using Pnukee.ERP.Interfaces.Kernel;

namespace Pnukee.ERP.Core.BackEnd.Controllers
{
    public class SistemaController : APIControllerBase
    {
        protected Sistema.Sistema Sistema { get; }

        public SistemaController(ISistema Sistema) : base(Sistema.CriarLogger("Controllers"))
        {
            this.Sistema = (Sistema.Sistema)Sistema;
        }
    }
}