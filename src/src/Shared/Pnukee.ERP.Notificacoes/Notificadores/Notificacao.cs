namespace Pnukee.ERP.Notificacoes.Notificadores
{
    public abstract class Notificacao : INotificacao
    {
        public NTFDestinos Destino { get; }

        protected Notificacao(NTFDestinos Destino)
        {
            this.Destino = Destino;
        }
        #region Implementation of INotificacao

        public INotificacao ExtenderEmail(EmailInfo Configs)
        {
            this.EmailInfo.Add(Configs);
            return this;
        }

        public object Tag { get; set; }

        #endregion

        protected internal List<EmailInfo> EmailInfo => new();

        public int OperadorOrigemID { get; set; }
    }
}
