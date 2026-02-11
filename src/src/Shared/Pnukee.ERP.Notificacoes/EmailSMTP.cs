namespace Pnukee.ERP.Notificacoes;

public class EmailSMTP : IEmailSMTP
{
    #region Implementation of IEmailSMTP

    public string Server { get; set; }
    public int Porta { get; set; }
    public string Username { get; set; }
    public string Senha { get; set; }

    #endregion
}