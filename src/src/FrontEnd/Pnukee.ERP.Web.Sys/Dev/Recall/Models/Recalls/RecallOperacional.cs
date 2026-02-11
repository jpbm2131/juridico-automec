using System;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Models
{
    public class RecallOperacional : ObjetoIndexado
    {

        public string Motivo { get; set; }
        public string Codigo { get; set; }
        public DateTime DataInformativo { get; set; }
        public string InstrucoesTecnicasHtml { get; set; }
        public string InstrucoesConvocacaoHtml { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}
