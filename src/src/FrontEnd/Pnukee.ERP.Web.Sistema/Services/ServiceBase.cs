
using Pnukee.ERP.Web.Sistema.Data;
using Serilog;

namespace Pnukee.ERP.Web.Sistema.Services;

public abstract class ServiceBase
{
    protected Sistema Sistema { get; }
    protected ILogger Log { get; }

    protected ServiceBase(Sistema Sistema, ILogger Log)
    {
        this.Sistema = Sistema;
        this.Log = Log;
        APIDBRest.Init(
            Sistema.Configs.APIPublicaUrlBase,
            Sistema.Configs.APIPrivadaUrlBase,
            Sistema.Configs.APIRequestTimeOut,
            Sistema.IniciarLogger("Rest"));
    }
}