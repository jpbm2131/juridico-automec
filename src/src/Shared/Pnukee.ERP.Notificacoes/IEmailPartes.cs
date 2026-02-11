using System.Net.Mail;

namespace Pnukee.ERP.Notificacoes;

public interface IEmailPartes
{
    public MailAddress De { get; }
    public MailAddress Para { get; }
    public MailAddress Bcc { get; set; }

}