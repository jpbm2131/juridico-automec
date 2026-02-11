using Microsoft.AspNetCore.Http;

namespace Pnukee.ERP.Core
{
    public static class Extensoes
    {

        public static string BaseUrl(this HttpRequest Request)
        {
            if (Request == null) return null;
            var uriBuilder = new UriBuilder(Request.Scheme, Request.Host.Host, Request.Host.Port ?? -1);
            if (uriBuilder.Uri.IsDefaultPort)
            {
                uriBuilder.Port = -1;
            }

            return uriBuilder.Uri.AbsoluteUri;
        }

    }
}
