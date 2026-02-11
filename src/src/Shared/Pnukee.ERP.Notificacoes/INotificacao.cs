namespace Pnukee.ERP.Notificacoes;

public interface INotificacao
{

    public INotificacao ExtenderEmail(EmailInfo Configs);
    public object Tag { get; set; }


}