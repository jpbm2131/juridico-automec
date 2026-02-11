using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Web.Sys.Code.Inicializacao;

namespace Pnukee.ERP.Web.Sys
{
    public class Program
    {
        public static void Main(string[] args)
        {

#if DEBUG
            var InDebugMode = true;
#else
            var InDebugMode = false;
#endif

            var Prog = new ProgramBase<Startup>("ERP Mec", LogConfigs.UseDefault(670, new SentryConfigs(
                "https://56a8fb01e5d248f8bdd8cd0760069323@o1133989.ingest.sentry.io/4504726738501632",
                !InDebugMode,
                InDebugMode),
                "Web-.Log"));
            Prog.Init(args);
        }

    }
}
