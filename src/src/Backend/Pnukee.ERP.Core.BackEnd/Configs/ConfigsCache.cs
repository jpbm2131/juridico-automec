using System.Collections.Concurrent;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Extensions = Pnukee.Framework.Net.Extensions;

namespace Pnukee.ERP.Core.BackEnd.Configs;

public class ConfigsCache
{
    private readonly Configuracoes _Configs;
    private static ConfigsCache _Instance;

    private readonly ConcurrentDictionary<Type, IConfigs> _ConfigsInstancesDic;
    private string _ConfigsJsonData;

    private ConfigsCache(Configuracoes Configs)
    {
        _Configs = Configs;
        _Instance = this;
        _ConfigsInstancesDic = new ConcurrentDictionary<Type, IConfigs>();
        Persistido = !string.IsNullOrEmpty(_Configs.ObterConfigsJsonData());

    }



    public T CarregarConfig<T>() where T : IConfigs
    {

        IConfigs Ret = null;

        if (!_ConfigsInstancesDic.TryGetValue(typeof(T), out Ret))
        {
            Ret = this.InstanciarECarregar<T>();

            if (Persistido)
            {
                _ConfigsInstancesDic.TryAdd(typeof(T), Ret);
            }

        }

        return (T)Ret;

    }

    private IConfigs InstanciarECarregar<T>() where T : IConfigs
    {
        IConfigs ConfigInstance = (IConfigs)Activator.CreateInstance(typeof(T), _Configs);
        this.PopularInstancia(ConfigInstance);

        return ConfigInstance;
    }

    private void PopularInstancia(IConfigs ConfigInstance)
    {

        if (!Persistido) return;

        if (string.IsNullOrEmpty(_ConfigsJsonData))
        {
            _ConfigsJsonData = _Configs.ObterConfigsJsonData();
        }

        if (string.IsNullOrEmpty(_ConfigsJsonData))
        {
            return;
        }

        var JData = JArray.Parse(_ConfigsJsonData);
        var JInstance = JData.FirstOrDefault(x =>
        {
            if (x.Type != JTokenType.Object) return false;
            var JKey = x["ConfigKey"];
            if (JKey is null || string.IsNullOrEmpty(JKey.Value<string>())) return false;
            return JKey.Value<string>()!.Equals(ConfigInstance.ConfigKey);

        });

        if (JInstance is not null)
        {
            ConfigInstance.IgnoreStore = true;
            JsonConvert.PopulateObject(JInstance.ToString(), ConfigInstance);
            ConfigInstance.IgnoreStore = false;
        }


    }

    public bool Persistido { get; private set; }


    public void PersistirCache()
    {
        var ConfigsInstances = _Configs.ObterConfigsObjects();
        _ConfigsJsonData = JsonConvert.SerializeObject(ConfigsInstances, Formatting.Indented);

        _ConfigsInstancesDic.Clear();

        Extensions.ForIn<IConfigs>(ConfigsInstances, (x) => { _ConfigsInstancesDic.TryAdd(x.GetType(), x); });

        _Configs.StoreConfigs(_ConfigsJsonData);

        Persistido = true;

    }

    public static ConfigsCache GetInstance(Configuracoes Configs)
    {
        return _Instance ??= new ConfigsCache(Configs);
    }

}