using System.Net.Mail;

namespace Pnukee.ERP.Notificacoes
{
    public class EmailInfo : IEmailPartes, IEmailSMTP
    {
        #region Implementation of IEmailInfo

        public EmailInfo(MailAddress De, MailAddress Para, IEmailSMTP SMTPInfo)
        {
            if (SMTPInfo == null) throw new ArgumentNullException(nameof(SMTPInfo));

            this.De = De ?? throw new ArgumentNullException(nameof(De));
            this.Para = Para ?? throw new ArgumentNullException(nameof(Para));

            this.Server = SMTPInfo.Server;
            this.Porta = SMTPInfo.Porta;
            this.Username = SMTPInfo.Username;
            this.Senha = SMTPInfo.Senha;

        }

        public MailAddress De { get; }
        public MailAddress Para { get; }
        public MailAddress Bcc { get; set; }
        #endregion

        #region Implementation of IEmailSMTP

        public string Server { get; set; }
        public int Porta { get; set; }
        public string Username { get; set; }
        public string Senha { get; set; }


        #endregion
    }
}
