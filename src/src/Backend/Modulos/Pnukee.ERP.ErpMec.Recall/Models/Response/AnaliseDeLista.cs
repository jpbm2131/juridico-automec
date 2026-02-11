using Mapster;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.ErpMec.Recall.DTOs.Analises;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.Framework.Net.Cadastal.Locais;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response
{
    public class AnaliseDeLista : IResponseModel
    {
        internal AnaliseDeLista(DTOs.Analises.AnaliseDeLista Analise, OperadorProvider OperadorProvider)
        {
            this.UFs = Analise.AnaliseDeUF.Select(x => new AnaliseDeUF(x, OperadorProvider)).ToArray();
            this.MontanteEstimado = Analise.MontanteEstimado;
            this.QuantidadeDeVeiculos = Analise.Quant;

        }

        public AnaliseDeUF[] UFs { get; set; }
        public decimal MontanteEstimado { get; set; }
        public int QuantidadeDeVeiculos { get; set; }

    }

    public class AnaliseDeUF
    {
        internal AnaliseDeUF(DTOs.Analises.AnaliseDeUF Analise, OperadorProvider OperadorProvider)
        {
            this.QuantidadeDeVeiculos = Analise.Quant;
            this.UF = Analise.UF;
            this.Cidades = Analise.Cidades.Select(x => new AnaliseDeCidade(x)).ToArray();
            this.MontanteEstimado = Analise.MontanteEstimado;
            this.PercentualRelativo = Analise.PercentualRelativo;
        }

        public AnaliseDeCidade[] Cidades { get; set; }

        [AdaptIgnore]
        public UF UF { get; set; }

        public int QuantidadeDeVeiculos { get; set; }
        public decimal MontanteEstimado { get; set; }
        public double PercentualRelativo { get; set; }
    }

    public class AnaliseDeCidade
    {
        internal AnaliseDeCidade(AnaliseDeCidades Analise)
        {
            this.Cidade = Analise.Cidade;
            this.QuantidadeVeiculos = Analise.Quant;
            this.MontanteEstimado = Analise.MontanteEstimado;
            this.PercentualRelativo = Analise.PercentualRelativo;
            this.Convocando = Analise.Convocando;
        }

        public bool Convocando { get; set; }
        public int QuantidadeVeiculos { get; set; }

        public string Cidade { get; set; }
        public decimal MontanteEstimado { get; set; }
        public double PercentualRelativo { get; set; }
    }
}
