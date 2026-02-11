using Pnukee.Framework.Net.Cadastal.Locais;

namespace Pnukee.ERP.ErpMec.Recall.DTOs.Analises;

internal class AnaliseDeUF
{
    public AnaliseDeUF(UF UF, AnaliseDeCidades[] AnaliseDeCidades)
    {
        this.UF = UF;
        this.Cidades = AnaliseDeCidades.OrderByDescending(x => x.Quant).ToArray();
    }

    public AnaliseDeCidades[] Cidades { get; }
    public int Quant => Cidades.Sum(x => x.Quant);
    public UF UF { get; }

    public decimal MontanteEstimado => Cidades.Sum(x => x.MontanteEstimado);
    public double PercentualRelativo => Math.Round(Cidades.Sum(x => x.PercentualRelativo), 2);

}