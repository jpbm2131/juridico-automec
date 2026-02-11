using Pnukee.ERP.Core.BackEnd.Configs;

namespace Pnukee.ERP.Core.BackEnd.Sistema.Configs
{
    public class KeysConfigs : ConfigsBase
    {
        public KeysConfigs(Configuracoes Configs) : base(Configs)
        {
        }

        private string _MasterKey = "ERP-PNUKEE@2022";
        private string _PrivateToken = "bofado8p7tr!xo-lyunaswexoyeSteco";

        public string MasterKey
        {
            get => _MasterKey;
            set
            {
                _MasterKey = value;
                base.Store();
            }
        }

        public string PrivateToken
        {
            get => _PrivateToken;
            set
            {
                _PrivateToken = value;
                base.Store();
            }
        }
    }
}
