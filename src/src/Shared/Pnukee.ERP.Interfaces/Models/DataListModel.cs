namespace Pnukee.ERP.Interfaces.Models
{
    public class DataListModel<T>
    {

        public int TotalItens { get; set; }
        public T[] Itens { get; set; }

    }
}
