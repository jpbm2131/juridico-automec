using Pnukee.ERP.Notificacoes;
using RabbitMQ.Client;

namespace Pnukee.ERP.Core.BackEnd.Sistema
{
    public class NotificacoesManagerEx : NotificacoesManager
    {
        public EmailInfo EmailGerencial { get; }

        public NotificacoesManagerEx(EmailInfo EmailGerencial, IConnection Rabbit) : base(Rabbit)
        {
            this.EmailGerencial = EmailGerencial;
        }



    }
}
