using System.Collections.Generic;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.WebControls;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls;

public abstract class gvitBaseWebControl : WebControl, IGridVeiculosInnerTable
{
    protected gvitBaseWebControl()
    {
    }

    protected gvitBaseWebControl(string TagName) : base(TagName)
    {
    }

    protected gvitBaseWebControl(string TagName, string cssClass) : base(TagName, cssClass)
    {
    }

    protected gvitBaseWebControl(string TagName, string cssClass = null, TagAttribute Attribute = default(TagAttribute)) : base(TagName, cssClass, Attribute)
    {
    }

    protected gvitBaseWebControl(string TagName, string cssClass = null, IEnumerable<TagAttribute> Attributes = null) : base(TagName, cssClass, Attributes)
    {
    }

    protected IGridVeiculosDataInnerTableSource Source { get; set; }
    public abstract StatusDeConvocacao StatusResponse { get; }
    public bool AdicionarBadgeRow { get; set; }

    public bool CheckSeRenderizaDoGrupo(StatusDeConvocacao GrupoStatus)
    {
        return GrupoStatus == this.StatusResponse;
    }
    public void AdicionarDados(IGridVeiculosDataInnerTableSource Source)
    {
        this.Source = Source;
    }

    protected void InserirTDBadge(WebControl TR)
    {
        if (AdicionarBadgeRow)
        {
            TR.Append("td", "badge-row").Controls.Add(new WebControl("span", "badge badge-interno badge-status-" + (int)StatusResponse).InserirTexto(StatusResponse.ToNome()));
        }
    }

    protected void InserirTDAction(WebControl TR, ConvocacaoDeGrupo Convocacao)
    {
        TR.Append("td", "text-end td-action")
            .Append("a", null, new TagAttribute("href", "/recall/veiculo/" + Convocacao.Veiculo.RegistroID))
            .Append("i", "fa-solid fa-play");
    }

    protected void InserirTDOperador(WebControl TR, ObjetoNomeIndex Operador)
    {
        TR.Append("td", "td-operador").InserirTexto(Operador.Nome);
    }

    protected void InserirLocalizacao(WebControl TR, VeiculoDeGrupo Veiculo)
    {
        var Cidade = Veiculo.Cidade?.SuperTrim();
        var UF = Veiculo.UF?.SuperTrim();

        if ((!Cidade.IsNullOrEmpty()) && Cidade.StartsWith("Pnukee."))
        {
            Cidade = string.Empty;
        }

        var Composto = Cidade + UF;

        if (Composto.IsNullOrEmpty())
        {
            Composto = "-";
        } else
        {
            if (!(Cidade.IsNullOrEmpty() || UF.IsNullOrEmpty()))
            {
                Composto = Cidade + " / " + UF;
            }

        }

        TR.Append("td", "td-loc").InserirTexto(Composto.SuperTrim());
    }

    protected void InserirTDFim(WebControl TR, ConvocacaoDeGrupo Convocacao)
    {
        var Data = Convocacao.DataFim.HasValue ? Convocacao.DataFim.Value.ToString("g") : "-";
        TR.Append("td", "td-fim td-data").InserirTexto(Data);
    }
}