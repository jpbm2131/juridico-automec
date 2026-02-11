namespace Pnukee.ERP.Core.BackEnd.Configs;

public interface IConfigs
{
    public string ConfigKey { get; }
    bool IgnoreStore { get; set; }
}