namespace Pnukee.ERP.Web.WebControls;

public class TH : TableCol
{
    public TH(string Conteudo) : base(Conteudo, "th")
    {
    }

    public TH(WebControl Conteudo) : base(Conteudo, "th")
    {
    }

    public TH(string Conteudo, ColAlinhamentos Alinhamento) : base(Conteudo, "th", Alinhamento)
    {
    }

    public TH(WebControl Conteudo, ColAlinhamentos Alinhamento) : base(Conteudo, "th", Alinhamento)
    {
    }

    private TH() : base("th")
    {

    }

    public static TH Vazia => new TH();
}