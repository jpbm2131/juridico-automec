using Pnukee.ERP.Core.BackEnd.Configs;
using Pnukee.ERP.Core.BackEnd.Sistema.Configs;

namespace Pnukee.ERP.Core.BackEnd.Sistema
{
    public class ERPConfigs : Configuracoes
    {
        private KeysConfigs _KeysConfigs;
        private GeraisConfigs _GeraisConfigs;

        public ERPConfigs(IConfigsRepository Repository) : base(Repository)
        {
        }

        public KeysConfigs Keys => _KeysConfigs ??= this.Cache.CarregarConfig<KeysConfigs>();
        public GeraisConfigs Gerais => _GeraisConfigs ??= this.Cache.CarregarConfig<GeraisConfigs>();
    }
}
