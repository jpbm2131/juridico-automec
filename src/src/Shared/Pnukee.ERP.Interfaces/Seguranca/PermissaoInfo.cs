namespace Pnukee.ERP.Interfaces.Seguranca
{
    public class PermissaoInfo
    {
        public PermissaoInfo(string Grupo, bool Disponivel, string Permissao, string Nome, string Descricao, bool Interna)
        {
            if (string.IsNullOrWhiteSpace(Permissao)) throw new ArgumentException("O valor não pode ser nulo ou apenas espaços em branco.", nameof(Permissao));
            if (string.IsNullOrWhiteSpace(Descricao)) throw new ArgumentException("O valor não pode ser nulo ou apenas espaços em branco.", nameof(Descricao));
            if (string.IsNullOrWhiteSpace(Nome)) throw new ArgumentException("O valor não pode ser nulo ou apenas espaços em branco.", nameof(Nome));

            this.Disponivel = Disponivel;
            this.Grupo = Grupo;
            this.Permissao = Permissao.ToLowerInvariant();
            this.Nome = Nome;
            this.Descricao = Descricao;
            this.Interna = Interna;
        }

        public bool Disponivel { get; }
        public string Grupo { get; }
        public string Permissao { get; }
        public string Nome { get; }
        public string Descricao { get; }
        public bool Interna { get; }

    }
}
