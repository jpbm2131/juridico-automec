namespace Pnukee.ERP.Notificacoes.Notificadores
{
    public class NTFErroCritico : Notificacao
    {
        public NTFErroCritico(string Titulo, string Mensagem, Exception Exeption) : base(new NTFDestinos().AddGerencial())
        {
            if (string.IsNullOrWhiteSpace(Titulo)) throw new ArgumentException("O valor não pode ser nulo ou em branco.", nameof(Titulo));
            if (string.IsNullOrWhiteSpace(Mensagem)) throw new ArgumentException("O valor não pode ser nulo ou em branco.", nameof(Mensagem));

            this.Titulo = Titulo;
            this.Mensagem = Mensagem;
        }

        public NTFErroCritico(string Titulo, string Mensagem) : this(Titulo, Mensagem, null)
        {
        }

        public string Titulo { get; }
        public string Mensagem { get; }

    }
}
