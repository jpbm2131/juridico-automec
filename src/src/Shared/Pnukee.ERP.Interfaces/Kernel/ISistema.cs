using Serilog;

namespace Pnukee.ERP.Interfaces.Kernel;

public interface ISistema
{

    ILogger Log { get; set; }
    string AppNome { get; }
    ILogger CriarLogger(string Contexto);

    ILoggerManager IniciarLogger(string Contexto);

}