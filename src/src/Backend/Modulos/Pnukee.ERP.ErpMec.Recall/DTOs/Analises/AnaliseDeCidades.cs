using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.DTOs.Analises;

internal class AnaliseDeCidades
{
    public AnaliseDeCidades(string Cidade, Veiculo[] Veiculos, ListaDeRecallAgregada Lista, AutorizacaoDeConvocacaoDeCidade[] CidadesSelecionadas)
    {
        this.Cidade = Cidade;
        this.Quant = Veiculos.SafeCount();
        this.MontanteEstimado = (Lista.Recall.Valor + Lista.Recall.Bonus) * Quant;
        this.PercentualRelativo = Math.Round((double)Quant / Lista.Veiculos.SafeCount() * 100, 2);
        this.Convocando = CidadesSelecionadas.Any(x => x.Cidade.Equals(Cidade, StringComparison.OrdinalIgnoreCase));

    }

    public bool Convocando { get; }
    public string Cidade { get; }
    public int Quant { get; set; }
    public decimal MontanteEstimado { get; }
    public double PercentualRelativo { get; }

}