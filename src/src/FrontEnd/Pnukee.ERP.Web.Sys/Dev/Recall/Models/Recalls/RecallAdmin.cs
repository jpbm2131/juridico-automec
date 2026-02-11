namespace Pnukee.ERP.Web.Sys.Dev.Recall.Models;

/// <summary>
/// Model contento informações de nivel administrativo de recall.
/// </summary>
public class RecallAdmin : RecallOperacional
{
    public decimal Valor { get; set; }
    public decimal Bonus { get; set; }
    public string Observacoes { get; set; }

}