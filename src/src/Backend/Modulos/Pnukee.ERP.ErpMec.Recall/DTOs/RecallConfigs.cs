using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    internal class RecallConfigs : ObjetoIndexado
    {
        public int ClienteID { get; set; }
        public int LicOperadores { get; set; }
        public long EspacoEmDiscoContratado { get; set; }
        public int ExpiracaoDeArquivoMinutos { get; set; }
        public decimal ValorDaConsulta { get; set; }
    }
}
