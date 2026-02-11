using Newtonsoft.Json;

namespace Pnukee.ERP.Core.BackEnd.Configs;

public abstract class ConfigsBase : IConfigs
{
    private readonly Configuracoes _Configs;

    protected ConfigsBase(Configuracoes Configs)
    {
        _Configs = Configs;
    }
    #region Implementation of IConfigs

    public string ConfigKey => GetType().Name;

    [JsonIgnore]
    public bool IgnoreStore { get; set; }

    #endregion

    protected void Store()
    {
        if (IgnoreStore) return;
        _Configs.StoreConfigs();
    }
}