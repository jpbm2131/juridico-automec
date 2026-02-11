using Serilog;

namespace Pnukee.ERP.Interfaces.Kernel;

public interface ILoggerManager
{
    ILogger CriarLogger();
    ILogger CriarLogger(string Contexto);
    string CurrentContexto { get; }
    ILoggerManager ObterLogManager(string Contexto);
    ILoggerManager IniciarContexto(string Contexto);
}