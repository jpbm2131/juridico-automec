using System;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Models
{
    public class ChassiGridInfoRecall : ObjetoIndexado
    {
        public string Codigo { get; set; }
        public string Motivo { get; set; }
        public decimal Bonus { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}
