using Microsoft.Extensions.Configuration;

namespace Pnukee.ERP.Interfaces.BackEnd.Gerais
{
    public class APIConfigsContainer
    {
        public string APINome { get; set; }
        public IConfigurationSection APIConfigs { get; set; }
    }
}
