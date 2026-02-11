namespace Pnukee.ERP.Web.Sys.Dev.Recall.Models.ListaStats
{
    public class AnaliseDeLista
    {

        public AnaliseDeUF[] UFs { get; set; }
        public decimal MontanteEstimado { get; set; }
        public decimal QuantidadeDeVeiculos { get; set; }
    }

    public class AnaliseDeUF
    {
        public AnaliseDeCidade[] Cidades { get; set; }
        public UF UF { get; set; }

        public int QuantidadeDeVeiculos { get; set; }
        public decimal MontanteEstimado { get; set; }
        public double PercentualRelativo { get; set; }
    }

    public class AnaliseDeCidade
    {
        public int QuantidadeVeiculos { get; set; }
        public string Cidade { get; set; }
        public decimal MontanteEstimado { get; set; }
        public double PercentualRelativo { get; set; }
        public bool Convocando { get; set; }
    }
}
