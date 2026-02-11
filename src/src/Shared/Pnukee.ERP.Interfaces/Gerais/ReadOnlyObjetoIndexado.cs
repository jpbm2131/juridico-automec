using Pnukee.Framework.Net;

namespace Pnukee.ERP.Interfaces.Gerais;

public class ReadOnlyObjetoIndexado : Objeto, IReadOnlyObjetoIndexado
{

    #region Implementation of IObjetoIndexado

    public int RegistroID { get; protected set; }

    #endregion

    protected override string GetToString()
    {
        return this.GetType().Name + $" - [{this.RegistroID}]";
    }

}
