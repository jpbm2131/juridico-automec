using Pnukee.ERP.Core.BackEnd.Dados;
using Pnukee.ERP.Core.BackEnd.Kernel;
using Pnukee.ERP.Core.BackEnd.Storage;
using Pnukee.ERP.Core.Kernel;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.BackEnd.Gerais;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.ERP.Notificacoes;

namespace Pnukee.ERP.Core.BackEnd.Sistema
{
    public class Sistema : Sistema<ERPConfigs>, IAplicacoesProvider
    {
        public APIConfigsContainer[] APIsConfigs { get; }
        private Aplicacoes _Aplicacoes;
        private readonly StorageProviders _StorageProviders;
        private readonly EmailInfo _EmailGerencial;
        private StorageManager _Storage;
        private NotificacoesManagerEx _Notificador;


        public Sistema(
            string APPNome,
            LoggerManager LoggerManager,
            ConexoesInfoBase ConexoesInfo,
            StorageProviders StorageProviders,
            APIConfigsContainer[] APIConfigs,
            EmailInfo EmailGerencial) : base(APPNome, LoggerManager)
        {
            this.APIsConfigs = APIConfigs;

            _StorageProviders = StorageProviders;
            _EmailGerencial = EmailGerencial;
            if (ConexoesInfo == null) throw new ArgumentNullException(nameof(ConexoesInfo));

#if DEBUG
            this.Conectores = ConexoesInfo.ObterConectores(LoggerManager.IniciarContexto("PostgreSQL").CriarLogger());
#else
            this.Conectores = ConexoesInfo.ObterConectores();
#endif

            this.Log = LoggerManager.CriarLogger("Sistema");
        }

        #region Overrides of Sistema<ERPConfigs,ERPApp>


        protected override ERPConfigs ObterConfigs()
        {
            return new ERPConfigs(new ConfigsRepository(this));
        }


        public IAplicacoes Aplicacoes => _Aplicacoes ??= new Aplicacoes(this);

        #endregion

        public StorageManager Storage => _Storage ??= new StorageManager(_StorageProviders.ToArray(), this);

        public NotificacoesManagerEx Notificador => _Notificador ??= new NotificacoesManagerEx(_EmailGerencial, ((Conectores)this.Conectores).Rabbit);


        public ILoggerManager ObterLogManager()
        {
            return this.IniciarLogger(string.Empty).ObterLogManager(string.Empty);
        }
    }
}