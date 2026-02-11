using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.Models
{
    public class Arquivo : ObjetoNomeIndex, IArquivoModel
    {

        public long Tamanho { get; set; }
        public DateTime Data { get; set; }
        public ObjetoNomeIndex Operador { get; set; }
    }
}
