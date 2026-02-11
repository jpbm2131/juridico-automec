namespace Pnukee.ERP.Web.Modulos.Recall.Models;

public interface IEspacoEmDisco
{
    long EspacoContratado { get; set; }
    long EspacoDisponivel { get; set; }
    long EspacoUtilizado { get; set; }
    long Arquivos { get; set; }
}