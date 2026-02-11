using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Modulos.Recall.Models
{
    public class ConvocacaoDeRecallGridItem : ObjetoIndexado
    {
        public string UF;

        public string Chassi { get; set; }
        public string Modelo { get; set; }
        public ObjetoNomeIndex Responsavel { get; set; }
        public string Cidade { get; set; }
        public DateTime Inicio { get; set; }
        public EstagiosDeConvocacao Estagio { get; set; }

        protected override string GetToString()
        {
            return this.RegistroID + " - " + this.Chassi.Ou("(SEM CHASSI)");
        }
    }
}
