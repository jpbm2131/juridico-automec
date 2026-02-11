using Pnukee.ERP.Core.Responses;
using Pnukee.Framework.Net.Cadastal.Docs;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response;

public class UDocModel
{
    public UDocModel(UDoc UDoc)
    {
        if (UDoc is null)
        {
            this.Numero = null;
            this.Tipo = new EnumInfo<UDocTipos>((int)UDocTipos.INDEFINIDO);
            return;
        }
        this.Numero = UDoc.ToString(true);
        this.Tipo = new EnumInfo<UDocTipos>((int)UDoc.Tipo);
    }

    public EnumInfo<UDocTipos> Tipo { get; set; }

    public string Numero { get; set; }
}