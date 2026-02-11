using System.ComponentModel.DataAnnotations;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Request;

public class NovaParteDeProcesso
{

    [Required]
    public string Nome { get; set; }
    [Required]
    public bool PoloPassivo { get; set; }
}