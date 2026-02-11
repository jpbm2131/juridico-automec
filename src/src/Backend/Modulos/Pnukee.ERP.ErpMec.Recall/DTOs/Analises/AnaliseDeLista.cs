namespace Pnukee.ERP.ErpMec.Recall.DTOs.Analises
{
    internal class AnaliseDeLista
    {
        public AnaliseDeUF[] AnaliseDeUF { get; set; }
        public decimal MontanteEstimado => AnaliseDeUF.Sum(x => x.MontanteEstimado);
        public int Quant => AnaliseDeUF.Sum(x => x.Quant);
    }
}
