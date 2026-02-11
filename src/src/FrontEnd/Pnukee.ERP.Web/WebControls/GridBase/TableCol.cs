using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls;

public abstract class TableCol : WebControl, IColuna
{
    protected TableCol(string Conteudo, string TagName) : base(TagName)
    {
        if (!Conteudo.IsNullOrEmpty())
        {
            if (Conteudo.EndsWith(":c", StringComparison.InvariantCultureIgnoreCase))
            {
                this.Alinhamento = ColAlinhamentos.CENTRO;
                Conteudo = Conteudo.InverseRemove(0, 2);
            }
            if (Conteudo.EndsWith(":e", StringComparison.InvariantCultureIgnoreCase))
            {
                this.Alinhamento = ColAlinhamentos.ESQUERDA;
                Conteudo = Conteudo.InverseRemove(0, 2);
            }
            if (Conteudo.EndsWith(":d", StringComparison.InvariantCultureIgnoreCase))
            {
                this.Alinhamento = ColAlinhamentos.DIREITA;
                Conteudo = Conteudo.InverseRemove(0, 2);
            }
            this.InserirTexto(Conteudo);
            this.Conteudo = new LiteralWebControl(Conteudo);
        }

    }
    protected TableCol(WebControl[] Conteudo, string TagName) : base(TagName)
    {
        this.Controls.AddRange(Conteudo);
    }
    protected TableCol(WebControl Conteudo, string TagName) : base(TagName)
    {
        this.Controls.Add(Conteudo);
    }
    protected TableCol(string TagName) : base(TagName)
    {
    }
    protected TableCol(string Conteudo, string TagName, ColAlinhamentos Alinhamento) : base(TagName)
    {
        this.Alinhamento = Alinhamento;

        if (!Conteudo.IsNullOrEmpty())
        {
            this.InserirTexto(Conteudo);
            this.Conteudo = new LiteralWebControl(Conteudo);
        }


    }

    protected TableCol(WebControl Conteudo, string TagName, ColAlinhamentos Alinhamento) : base(TagName)
    {
        this.Alinhamento = Alinhamento;
        this.Controls.Add(Conteudo);
    }
    protected TableCol(string TagName, ColAlinhamentos Alinhamento) : base(TagName)
    {
        this.Alinhamento = Alinhamento;
    }

    public override string Render()
    {
        switch (this.Alinhamento)
        {
            case ColAlinhamentos.ESQUERDA:
                this.AddClass("text-start");
                break;
            case ColAlinhamentos.DIREITA:
                this.AddClass("text-end");
                break;
            case ColAlinhamentos.CENTRO:
                this.AddClass("text-center");
                break;
            default:
                //Alinhamento a esqueda (natural)
                break;
        }

        if (ColSpan > 0)
        {
            this.AddAttribute(new TagAttribute("colspan", this.ColSpan.ToString()));
        }

        return base.Render();
    }

    public WebControl Conteudo;

    #region Implementation of IColuna

    public ColAlinhamentos Alinhamento { get; set; }
    public int ColSpan { get; set; }

    #endregion
}