using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Modulos.Recall.Models
{
    public class RecallDeLista : ObjetoIndexado
    {

        public DateTime Emissao { get; set; }
        public TiposDeRecall Tipo { get; set; }
        public string Codigo { get; set; }
        public string Assunto { get; set; }
        public NomeIndex Responsavel { get; set; }
        public string DownloadKey { get; set; }
    }
}
