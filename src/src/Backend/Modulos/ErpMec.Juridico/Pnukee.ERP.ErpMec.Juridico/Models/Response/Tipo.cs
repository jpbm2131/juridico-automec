using Pnukee.ERP.Core.Responses.Models;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response;

public class Tipo : NomeIndex
{

    public Tipo(DTOs.Tipo Tipo) : base(Tipo)
    {
        this.TagBgColor = Tipo.TagBgColor;
        this.TagFgColor = Tipo.TagFgColor;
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