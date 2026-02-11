using Pnukee.Framework.Net;

namespace Pnukee.ERP.Interfaces.Gerais;

public class ReadOnlyObjetoNomeIndex : IReadOnlyObjetoNomeIndex
{


    #region Implementation of IReadOnlyObjetoIndexado

    public int RegistroID { get; protected set; }

    #endregion

    #region Implementation of IReadOnlyObjetoNomeIndex

    public string Nome { get; protected set; }

    #endregion

    public override string ToString()
    {
        var Nm = this.Nome ?? $"{{{this.GetType().Name}}} ";
        return Nm + $"[{this.RegistroID}]";
    }


}