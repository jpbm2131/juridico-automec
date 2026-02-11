using Pnukee.Framework.Net;

namespace Pnukee.ERP.Interfaces.Gerais;

public interface ITagInfo : IObjetoNomeIndex
{
    public string TagBgColor { get; set; }
    public string TagFgColor { get; set; }
}