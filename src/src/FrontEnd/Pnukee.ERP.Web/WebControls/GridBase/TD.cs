namespace Pnukee.ERP.Web.WebControls;

public class TD : TableCol
{
    public TD(string Conteudo) : base(Conteudo, "td")
    {
    }

    public TD(WebControl Conteudo) : base(Conteudo, "td")
    {
    }
    public TD(WebControl[] Conteudo) : base(Conteudo, "td")
    {
    }
    public TD(string Conteudo, ColAlinhamentos Alinhamento) : base(Conteudo, "td", Alinhamento)
    {
    }

    public TD(WebControl Conteudo, ColAlinhamentos Alinhamento) : base(Conteudo, "td", Alinhamento)
    {
    }
}