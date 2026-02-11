namespace Pnukee.ERP.Web.Modulos.Recall.Models
{
    public class EspacoEmDisco : IEspacoEmDisco
    {
        public long EspacoContratado { get; set; }
        public long EspacoDisponivel { get; set; }
        public long EspacoUtilizado { get; set; }
        public long Arquivos { get; set; }
    }
}
