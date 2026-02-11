using Pnukee.ERP.Core.Responses.Models;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response;

public class Status : NomeIndex
{

    public Status(DTOs.Status Status) : base(Status)
    {
        this.TagBgColor = Status.TagBgColor;
        this.TagFgColor = Status.TagFgColor;
    }

    /// <example>
    /// #ff0000
    /// </example>
    public string TagBgColor { get; set; }

    /// <example>
    /// #ffffff
    /// </example>
    public string TagFgColor { get; set; }

}