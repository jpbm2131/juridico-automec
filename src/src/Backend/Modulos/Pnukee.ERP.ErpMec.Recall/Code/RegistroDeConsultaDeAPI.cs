using Pnukee.ERP.Interfaces.BackEnd.Gerais;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.Code
{
    internal class RegistroDeConsultaDeAPI : ObjetoIndexado
    {
        public string Key { get; set; }
        public PesquisaAPIKeyTipos KeyTipo { get; set; }
        public DateTime Data { get; set; }
        public string Dados { get; set; }
    }
}
