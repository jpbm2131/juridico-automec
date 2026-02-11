using Microsoft.Extensions.Configuration;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.BackEnd.Gerais;
using Serilog;

namespace Pnukee.ERP.ErpMec.Recall.PesquisaProprietario
{
    internal abstract class APIGatewayBase
    {
        public APIConfigsContainer Configs { get; }

        protected APIGatewayBase(LoggerManager LogManager, APIConfigsContainer[] Configs)
        {
            this.Log = LogManager.CriarLogger("Gateway " + this.Nome);
            this.Configs = Configs.FirstOrDefault(x => x.APINome.Equals(this.Nome.Replace(" ", ""), StringComparison.OrdinalIgnoreCase));
            this.Ativo = ChecarAtivo();

        }

        protected ILogger Log { get; }

        protected abstract bool ChecarAtivo();

        public bool Ativo { get; set; }
        public abstract string Nome { get; }

        protected T CriarConfigs<T>()
        {
            var Cfgs = Activator.CreateInstance<T>();
            this.Configs.APIConfigs.Bind(Cfgs);
            return Cfgs;

        }
    }
}
