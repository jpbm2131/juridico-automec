using Mapster;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response
{
    public class ListaDeRecall : ListaResponse<RecallListItem>
    {
        public ListaDeRecall(IEnumerable<DTOs.Recall> Recalls)
        {
            this.AddRange(Recalls.Select(x => new RecallListItem(x)));
        }
    }

    public class RecallListItem
    {
        public RecallListItem(DTOs.Recall Recall)
        {
            Recall.Adapt(this);
        }

        public int RegistroID { get; set; }
        public string Codigo { get; set; }
        public string Motivo { get; set; }
        public bool Ativo { get; set; }

    }
}
