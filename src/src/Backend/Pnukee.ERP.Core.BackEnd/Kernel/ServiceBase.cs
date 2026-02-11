using Pnukee.ERP.Core.BackEnd.Dados;
using Pnukee.ERP.Interfaces.BackEnd.Kernel;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net.Data.BD;
using Serilog;

namespace Pnukee.ERP.Core.BackEnd.Kernel;

public abstract class ServiceBase<D, S> : IServicoDeModulo, IBDConectorProvider where D : DataLayer where S : ISistema
{
    private D _Data;
    public Sistema.Sistema Sistema { get; }

    protected ServiceBase(S Sistema)
    {
        this.Sistema = Sistema as Sistema.Sistema;
        this.Log = Sistema.IniciarLogger(this.GetType().Name.Replace("Service", ".Service")).CriarLogger();
    }

    public ILogger Log { get; set; }

    protected D Data
    {
        get { return _Data ??= _Data = this.ObterDataLayer(this.Sistema.Conectores, CriarDataLogger()); }
    }

    protected abstract D ObterDataLayer(IConectores Conectores, ILogger Logger);

    private ILogger CriarDataLogger()
    {
        return Sistema.CriarLogger("DataServices." + GetType().Name.Replace("Service", ""));
    }

    public BDConector ObterBDConector()
    {
        return Data.ObterBDConector();
    }


}