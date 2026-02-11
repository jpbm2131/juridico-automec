using Pnukee.ERP.Core.BackEnd.Configs;
using Pnukee.ERP.Core.BackEnd.Dados;

namespace Pnukee.ERP.Core.BackEnd.Sistema;

internal class ConfigsRepository : IConfigsRepository
{
    private readonly Sistema _Sistema;

    public ConfigsRepository(Sistema Sistema)
    {
        _Sistema = Sistema;
    }

    #region Implementation of IConfigsRepository

    public string ObterConfigsJsonData()
    {
        return ((Conectores)_Sistema.Conectores).BDConector.ObterFlag<string>("SELECT configs from configs limit 1", string.Empty);
    }

    public void StoreConfigs(string JData)
    {
        var HasRegistro = ((Conectores)_Sistema.Conectores).BDConector.ObterFlag<long>("SELECT count(*) from configs", 0) > 0;


        JData = JData.Replace("'", "''");

        if (!HasRegistro)
        {
            ((Conectores)_Sistema.Conectores).BDConector.ExecutarSQL($"INSERT INTO configs (configs) VALUES ('{JData}')");
        } else
        {
            ((Conectores)_Sistema.Conectores).BDConector.ExecutarSQL($"UPDATE configs set configs = '{JData}'");
        }

    }

    #endregion
}