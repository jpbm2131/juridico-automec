using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.Models;

public class TipoProcessual : ObjetoNomeIndex, ITagInfo
{
    /// <example>
    /// #ff0000
    /// </example>
    public string TagBgColor { get; set; }

    /// <example>
    /// #ffffff
    /// </example>
    public string TagFgColor { get; set; }

}