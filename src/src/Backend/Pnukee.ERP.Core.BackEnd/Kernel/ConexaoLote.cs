using Pnukee.Framework.Net.Data.BD;

namespace Pnukee.ERP.Core.BackEnd.Kernel;

public class ConexaoLote : IDisposable
{
    private readonly BDConexaoControle TID;

    public ConexaoLote(BDConector BDConnector)
    {
        this.TID = BDConnector.Conectar();
    }

    #region IDisposable

    public void Dispose()
    {
        TID?.Dispose();
    }

    #endregion
}