using Microsoft.Extensions.Hosting;
using Pnukee.ERP.Core.BackEnd.Sistema;
using Pnukee.ERP.Interfaces.Kernel;

namespace Pnukee.ERP.BackgroundServices.Notificacoes
{
    public class NotificacaoService : BackgroundService
    {
        public Sistema Sistema { get; }

        public NotificacaoService(ISistema Sistema)
        {
            this.Sistema = (Sistema)Sistema;
        }

        #region Overrides of BackgroundService

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(500, stoppingToken);
                } catch (OperationCanceledException)
                {
                    //Ignorar
                }
            }
        }

        #endregion
    }
}
