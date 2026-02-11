using Pnukee.ERP.Interfaces.Kernel;

namespace Pnukee.ERP.Web.Sistema.Rest;

public class RestService
{
    public ILoggerManager LogManager { get; }
    private readonly Uri _APIPublicaUrlBase;
    private readonly Uri _APIPrivadaUrlBase;
    private readonly string _PrivateToken;
    private readonly Uri _MockAPIPublicaUrlBase;
    private readonly Uri _MockAPIPrivadaUrlBase;
    private APIPriv _Priv;
    private APIPub _API;

    public RestService(Uri APIPublicaUrlBase, Uri APIPrivadaUrlBase, string PrivateToken, Uri MockAPIPublicaUrlBase, Uri MockAPIPrivadaUrlBase, ILoggerManager LogManager)
    {
        this.LogManager = LogManager;
        _APIPublicaUrlBase = APIPublicaUrlBase;
        _APIPrivadaUrlBase = APIPrivadaUrlBase;
        _PrivateToken = PrivateToken;
        _MockAPIPublicaUrlBase = MockAPIPublicaUrlBase;
        _MockAPIPrivadaUrlBase = MockAPIPrivadaUrlBase;
    }

    public APIPriv Priv => _Priv ??= new APIPriv(_APIPrivadaUrlBase, _MockAPIPrivadaUrlBase, _PrivateToken, LogManager.IniciarContexto("API.Publica").CriarLogger());
    public APIPub API => _API ??= new APIPub(_APIPublicaUrlBase, _MockAPIPublicaUrlBase, LogManager.IniciarContexto("API.Publica").CriarLogger());

}