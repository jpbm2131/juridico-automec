using Pnukee.ERP.Core.BackEnd.Controllers;
using Pnukee.ERP.ErpMec.Juridico.Aplicacao;
using Pnukee.ERP.Interfaces.Kernel;

namespace Pnukee.ERP.ErpMec.Juridico.Controllers
{
    public abstract class JuridicoAuthControllerBase : APIAuthController
    {
        private JuridicoAPP _APP;
        private readonly JuridicoService _Service;

        protected JuridicoAuthControllerBase(ISistema Sistema) : base(Sistema)
        {
            _Service = new JuridicoService(Sistema);
        }

        public JuridicoAPP APP => _APP ??= new JuridicoAPP(Sistema, _Service);

    }
}
