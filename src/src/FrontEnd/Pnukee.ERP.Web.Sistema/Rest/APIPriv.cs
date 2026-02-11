using Pnukee.Framework.Net;
using Serilog;

namespace Pnukee.ERP.Web.Sistema.Rest;

public class APIPriv : RestAPIBase
{
    private readonly string _PrivateToken;

    public APIPriv(Uri APIUrlBase, Uri MockAPIUrlBase, string PrivateToken, ILogger Logger) : base(APIUrlBase, MockAPIUrlBase, Logger)
    {
        _PrivateToken = PrivateToken;
    }

    public RetornoDeOperacao<string> Get(string EndPoint, int Versao)
    {
        return DoGet(EndPoint, Versao, _PrivateToken);
    }
}