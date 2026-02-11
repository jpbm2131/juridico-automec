namespace Pnukee.ERP.Interfaces.BackEnd.Auth
{
    public interface IOperadoresSource
    {
        IOperador[] ObterOperadores(int ClienteID, bool IgnorarCache = false);
        IOperador ObterOperador(int OperadorID, int ClienteID);
    }

    public interface IOperadorProviderSource
    {
        OperadorProvider ObterOperadoresProvider(int ClienteID);
    }

    public class OperadorProvider
    {
        private int ClienteID { get; }
        private readonly IOperadoresSource _OperadoresSource;

        public OperadorProvider(int ClienteID, IOperadoresSource OperadoresSource)
        {
            if (ClienteID <= 0) throw new ArgumentOutOfRangeException(nameof(ClienteID));
            this.ClienteID = ClienteID;
            _OperadoresSource = OperadoresSource ?? throw new ArgumentNullException(nameof(OperadoresSource));
        }

        public IOperador ObterOperador(int OperadorID)
        {
            return _OperadoresSource.ObterOperador(OperadorID, ClienteID);
        }
    }
}
