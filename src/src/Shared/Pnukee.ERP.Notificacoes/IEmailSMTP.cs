namespace Pnukee.ERP.Notificacoes
{

    public interface IEmailSMTP
    {

        public string Server { get; set; }
        public int Porta { get; set; }
        public string Username { get; set; }
        public string Senha { get; set; }


    }
}
