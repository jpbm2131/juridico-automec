using System;
using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Models
{
    public class RecallParaConvocacao : ObjetoIndexado
    {

        public string Codigo { get; set; }
        public string Motivo { get; set; }
        public NomeIndex Responsavel { get; set; }
        public int QuantVeiculos { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}
