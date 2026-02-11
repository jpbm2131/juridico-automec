using Pnukee.ERP.Core.Kernel;

namespace Pnukee.ERP.Core.BackEnd.Configs
{

    public abstract class Configuracoes : IConfiguracoes
    {
        private readonly IConfigsRepository _Repository;
        private readonly ConfigsCache _ConfigsCache;



        protected Configuracoes(IConfigsRepository Repository)
        {
            _Repository = Repository;
            _ConfigsCache = ConfigsCache.GetInstance(this);
            if (!_ConfigsCache.Persistido)
            {
                _ConfigsCache.PersistirCache();

            }
        }

        protected ConfigsCache Cache => _ConfigsCache;

        #region Persistencia

        internal string ObterConfigsJsonData()
        {
            return _Repository.ObterConfigsJsonData();
        }
        internal void StoreConfigs()
        {
            _ConfigsCache.PersistirCache();
        }


        internal void StoreConfigs(string JConfigs)
        {
            _Repository.StoreConfigs(JConfigs);
        }

        internal IConfigs[] ObterConfigsObjects()
        {
            var Props = this.GetType().GetProperties();

            var Objs = new List<IConfigs>();

            foreach (var Prop in Props)
            {
                if (Prop.PropertyType.IsAssignableTo(typeof(IConfigs)))
                {
                    Objs.Add((IConfigs)Prop.GetValue(this));
                }
            }

            return Objs.ToArray();
        }

        #endregion
    }
}
