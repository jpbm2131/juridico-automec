using Pnukee.Framework.Net;

namespace Pnukee.ERP.Interfaces.Gerais;

public interface IArquivoModel : IReadOnlyObjetoNomeIndex
{
    public DateTime Data { get; set; }
    public ObjetoNomeIndex Operador { get; set; }
    public long Tamanho { get; set; }
}