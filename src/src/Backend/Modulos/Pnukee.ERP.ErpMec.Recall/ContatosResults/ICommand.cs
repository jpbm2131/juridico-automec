using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.ContatosResults;

public interface ICommand
{
    public RetOk Execute();
}

public abstract class CommandComResult<T> : ICommand
{
    private RetornoDeOperacao<T> _Result;

    public T Result
    {
        get
        {
            if (_Result is null)
            {
                throw new InvalidOperationException("O comando ainda não foi executado");
            }

            return _Result.Retorno;
        }
    }

    #region Implementation of ICommand

    public RetOk Execute()
    {
        _Result = this.OnExecute();
        return _Result.ToRetOk();

    }

    protected abstract RetornoDeOperacao<T> OnExecute();

    #endregion
}