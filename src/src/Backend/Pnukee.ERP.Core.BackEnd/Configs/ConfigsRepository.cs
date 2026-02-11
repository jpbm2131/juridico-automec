namespace Pnukee.ERP.Core.BackEnd.Configs
{
    public interface IConfigsRepository
    {
        public string ObterConfigsJsonData();
        public void StoreConfigs(string JData);
    }
}
