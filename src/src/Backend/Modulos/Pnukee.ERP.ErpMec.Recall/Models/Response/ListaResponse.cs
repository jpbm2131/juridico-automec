using Pnukee.ERP.Core.Responses;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response;

public class ListaResponse<T> : IResponseModel
{
    private readonly List<T> _ItensBuffer = new();
    public ListaResponse()
    {

    }

    public ListaResponse(IEnumerable<T> Itens)
    {
        if (Itens is not null)
        {
            _ItensBuffer.AddRange(Itens.ToArray());
        }

    }

    public void Add(T Item)
    {
        _ItensBuffer.Add(Item);
    }
    public void AddRange(IEnumerable<T> Itens)
    {
        if (Itens.SafeCount() > 0)
        {
            _ItensBuffer.AddRange(Itens.ToArray());
        }

    }
    public int TotalItens => _ItensBuffer.Count();
    public T[] Itens => _ItensBuffer.ToArray();

}