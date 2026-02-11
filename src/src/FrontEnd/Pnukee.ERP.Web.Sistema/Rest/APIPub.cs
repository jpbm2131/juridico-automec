using Pnukee.Framework.Net;
using Serilog;

namespace Pnukee.ERP.Web.Sistema.Rest;

public class APIPub : RestAPIBase
{
    public APIPub(Uri APIUrlBase, Uri MockAPIUrlBase, ILogger Logger) : base(APIUrlBase, MockAPIUrlBase, Logger)
    {

    }

    public RetornoDeOperacao<string> Get(string EndPoint, int Versao, string Token)
    {
        return DoGet(EndPoint, Versao, Token);
    }
}