using Pnukee.ERP.Interfaces.Seguranca;

namespace Pnukee.ERP.Interfaces.BackEnd.Auth;

public class OperadorComPermissoes : IOperador
{
    public string[] Permissoes { get; set; }
    public string[] Proibicoes { get; set; }

    public ClassesDeAcesso ClasseDeAcesso { get; set; }

    #region Implementation of IReadOnlyObjetoIndexado

    public int RegistroID { get; set; }

    #endregion

    #region Implementation of IReadOnlyObjetoNomeIndex

    public string Nome { get; set; }

    #endregion
}