namespace Pnukee.ERP.Notificacoes.Notificadores
{
    public class NTFLink : Notificacao
    {
        public NTFLink(NTFDestinos Destino, string Titulo, string Mensagem, string Link) : base(Destino)
        {
            this.Titulo = Titulo;
            this.Mensagem = Mensagem;
            this.Link = Link;
        }

        public string Titulo { get; }
        public string Mensagem { get; }
        public string Link { get; }

    }
}
