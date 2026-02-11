using Pnukee.ERP.Core.BackEnd.Dados;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD;
using Serilog;

// ReSharper disable VirtualMemberCallInConstructor

namespace Pnukee.ERP.Core.BackEnd.Kernel
{
    public abstract class AplicacaoBase
    {
        public Sistema.Sistema Sistema { get; }

        protected AplicacaoBase(ISistema Sistema)
        {
            this.Sistema = (Sistema.Sistema)Sistema;
            this.LogContext = Sistema.IniciarLogger(this.ExtrairAPPName() ?? this.GetType().Name);
            this.Log = this.LogContext.CriarLogger();
        }

        protected ILoggerManager LogContext { get; }

        public ILogger Log { get; set; }

        protected virtual string ExtrairAPPName()
        {
            var APPNome = this.GetType().Name;
            if (APPNome.EndsWith("APP", StringComparison.OrdinalIgnoreCase))
            {
                return APPNome.InverseRemove(0, 3);
            }

            return APPNome;
        }

        protected ConexaoLote IniciarLoteConexao(IBDConectorProvider BDProvider)
        {
            return new ConexaoLote(BDProvider.ObterBDConector());
        }

        protected BDTransacaoControle IniciarTransacao(IBDConectorProvider BDProvider)
        {
            return BDProvider.ObterBDConector().IniciarTransacao();
        }

    }
}
