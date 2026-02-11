using Pnukee.ERP.Interfaces.Seguranca;

namespace Pnukee.ERP.Interfaces.Modulos;

public interface IPermissaoSource
{
    public PermissaoInfo[] ObterListaDePermissoes();
}