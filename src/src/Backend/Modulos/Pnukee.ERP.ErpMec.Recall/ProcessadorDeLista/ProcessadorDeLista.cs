using System.Diagnostics;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;
using Serilog;

namespace Pnukee.ERP.ErpMec.Recall.ProcessadorDeLista
{
    internal class ProcessadorDeLista
    {

        private readonly ILoggerManager _LogManager;
        public ILogger Log { get; }

        public ProcessadorDeLista(ILoggerManager LogManager)
        {
            _LogManager = LogManager;
            Log = LogManager.CriarLogger();
        }

        public RetornoDeOperacao<ListaItem[]> Parsear(Stream ArquivoStream)
        {

            try
            {
                var St = new Stopwatch();
                St.Start();
                using var DP = new XLSDataPackSource(ArquivoStream, _LogManager.CriarLogger("DataPackSource"));
                var Ret = new RetornoDeOperacao<ListaItem[]>(new ListaItemFiller(DP, _LogManager.CriarLogger("ListaItemFiller")).ObterListaPopulada());
                St.Stop();

                if (Ret)
                {
                    Log.AddVar("Tempo Proc", St.ElapsedMilliseconds + " ms")
                        .AddVar("Total Registros", Ret.Retorno.Length).Information("Lista Parseada - Total de Registros " + Ret.Retorno.Length.ToString());
                } else
                {
                    Log.AddVar("Tempo Proc", St.ElapsedMilliseconds + " ms").ToError(Ret.Exception, $"Ocorreu um erro parseando a lista.");
                }

                return Ret;

            } catch (Exception e)
            {

                Log.ToError(e, $"Ocorreu um erro ao processar a lista do arquivo");
                return new RetornoDeOperacao<ListaItem[]>(e);
            }

        }




    }
}
