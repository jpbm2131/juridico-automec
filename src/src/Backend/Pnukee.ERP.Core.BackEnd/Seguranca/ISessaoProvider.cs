using Pnukee.ERP.Interfaces.BackEnd.Auth;

namespace Pnukee.ERP.Core.BackEnd.Seguranca
{
    public interface ISessaoProvider
    {
        ISessao ObterSessao();
    }
}
