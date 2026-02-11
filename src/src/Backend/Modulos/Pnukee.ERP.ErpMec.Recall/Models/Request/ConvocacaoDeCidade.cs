using Pnukee.ERP.Interfaces.Atributos;

namespace Pnukee.ERP.ErpMec.Recall.Models.Request
{
    public class ConvocacaoDeCidade
    {
        [UF]
        public string UF { get; set; }
        [Requerido]
        public string Cidade { get; set; }
    }
}
