using Pnukee.ERP.API.Inicializacao;
using Pnukee.ERP.Core.Logs;

namespace Pnukee.ERP.API.Privada;

public static class Program
{


    public static void Main(string[] args)
    {
#if DEBUG
        var InDebugMode = true;
#else
        var InDebugMode = false;
#endif

        try
        {
            var Prog = new ProgramBase<Startup>("ERP API Privada",
                LogConfigs.UseDefault(
                    600,
                    new SentryConfigs(
                        "https://b19b18408c644951aa8902cc92669fbd@o1133989.ingest.sentry.io/4504712396275712",
                        !InDebugMode,
                        InDebugMode),
                    "Priv-.Log")
            );

            Prog.Init(args);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            Console.ReadKey();
            throw;
        }



    }


}
