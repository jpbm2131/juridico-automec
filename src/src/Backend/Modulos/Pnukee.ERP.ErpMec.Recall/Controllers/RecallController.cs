using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Interfaces.Kernel;
namespace Pnukee.ERP.ErpMec.Recall.Controllers
{
    [Route("/v1/recall")]
    [Produces("application/json")]
    [Authorize]
    public partial class RecallController : RecallAuthControllerBase
    {
        public RecallController(ISistema Sistema) : base(Sistema)
        {
        }

    }


}


