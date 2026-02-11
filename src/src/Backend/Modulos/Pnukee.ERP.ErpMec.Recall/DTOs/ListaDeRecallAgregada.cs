namespace Pnukee.ERP.ErpMec.Recall.DTOs;

public class ListaDeRecallAgregada : ListaDeRecall
{
    public Veiculo[] Veiculos { get; set; }
    public Recall Recall { get; set; }
}