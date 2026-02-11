using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.Kernel;
using Serilog;

namespace Pnukee.ERP.Core.Kernel;

public abstract class Sistema<C> : ISistema where C : IConfiguracoes
{
    private readonly LoggerManager _LoggerManager;
    private C _Configs;

    protected Sistema(string APPNome, LoggerManager LoggerManager)
    {

        this.AppNome = APPNome ?? throw new ArgumentNullException(nameof(APPNome));
        _LoggerManager = LoggerManager ?? throw new ArgumentNullException(nameof(LoggerManager));
        this.Log = LoggerManager.CriarLogger("Sistema");
    }

    public C Configs => _Configs ??= this.ObterConfigs();


    protected abstract C ObterConfigs();


    #region Implementation of ISistema

    public ILogger Log { get; set; }
    public string AppNome { get; }
    public IConectores Conectores { get; protected set; }
    public ILogger CriarLogger(string Contexto)
    {
        return _LoggerManager.CriarLogger(Contexto);
    }

    public ILoggerManager IniciarLogger(string Contexto)
    {
        return _LoggerManager.IniciarContexto(Contexto);
    }

    #endregion
}