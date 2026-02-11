using Pnukee.ERP.Globals.Kernel;

namespace Pnukee.ERP.Interfaces.Kernel;

public interface IAplicacoes
{
    T ObterAplicacao<T>() where T : IModuloAPP;
}