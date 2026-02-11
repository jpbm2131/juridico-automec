using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Docs;

namespace Pnukee.ERP.ErpMec.Recall.ProcessadorDeLista
{
    internal class ListaItem
    {
        public VeiculoListaItem Veiculo { get; set; }
        public ProprietarioListaItem Proprietario { get; set; }

    }

    internal class VeiculoListaItem
    {
        public string Placa { get; set; }
        public string Chassi { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }

    }
    internal class ProprietarioListaItem
    {
        public string Nome { get; set; }
        public UDoc UDoc { get; set; }
        public EnderecoListItem Endereco { get; set; }
        public ContatosListItem Contatos { get; set; }

    }

    internal class ContatosListItem
    {
        public string[] Telefones { get; set; }
        public string[] Emails { get; set; }
    }

    internal class EnderecoListItem
    {
        public string CEP { get; set; }
        public string Endereco { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string UF { get; set; }
        public bool Valido => !this.UF.IsNullOrEmpty() || (!this.CEP.IsNullOrEmpty() && this.CEP.SomenteNumeros().Length == 8 && !this.Endereco.IsNullOrEmpty());
        public void Invalidar()
        {
            this.CEP = null;
            this.Endereco = null;
            this.Bairro = null;
            this.Cidade = null;
            this.UF = null;
        }
    }
}
