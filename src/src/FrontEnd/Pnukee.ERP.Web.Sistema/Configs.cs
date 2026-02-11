using Pnukee.ERP.Core.Kernel;

namespace Pnukee.ERP.Web.Sistema
{
    public class Configs : IConfiguracoes
    {
        public Uri CDNBase { get; set; }
        public Uri HelpHost { get; set; }
        public Uri APIPublicaUrlBase { get; set; }
        public Uri APIPrivadaUrlBase { get; set; }
        public int APIRequestTimeOut { get; set; }
        public string PrivateToken { get; set; }
        public bool IgnorarCDN { get; set; }
        public Uri MockAPIPublicaUrlBase { get; set; }
        public Uri MockPrivPublicaUrlBase { get; set; }
    }


}
