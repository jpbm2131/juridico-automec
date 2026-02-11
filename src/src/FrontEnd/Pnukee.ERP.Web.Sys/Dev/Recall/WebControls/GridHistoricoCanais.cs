namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls
{
    public class GridHistoricoCanais //: GridWebControlBase
    {
        //    private readonly CanalDeContato[] _Canais;

        //    public GridHistoricoCanais(CanalDeContato[] Canais) : base(false, false, false)
        //    {
        //        _Canais = Canais;
        //        this.AddClass("js-tbl-hist-canais");
        //    }

        //    #region Overrides of GridWebControlBase

        //    protected override IEnumerable ObterDadosDoGrid()
        //    {
        //        return _Canais;
        //    }

        //    protected override TBody CriarBody()
        //    {

        //        var TRs = new List<TR>();

        //        foreach (var Canal in _Canais)
        //        {
        //            foreach (var Hist in Canal.Historico)
        //            {
        //                var TDFone = new TD(Telefone.TryParse(Canal.CanalKey).ToString(true, true).Replace(") 0", ") "));
        //                TDFone.AddClass("fw-semibold");

        //                var TDBadge = new TD(ObterBadgeDeStatusDeCanal(Hist));
        //                var TDData = new TD(Hist.Data.ToString("g"));
        //                var TDOperador = new TD(Hist.Operador.Nome);
        //                var TDDetalhes = new TD(Hist.Detalhes);

        //                var TR = new TR(TDFone, TDBadge, TDData, TDOperador, TDDetalhes);
        //                TRs.Add(TR);

        //            }


        //        }

        //        return new TBody(TRs.ToArray());

        //    }

        //    private WebControl ObterBadgeDeStatusDeCanal(HistoricoDeContato Historico)
        //    {
        //        var Status = Historico.Status.ToNome();
        //        var Attr = Historico.Status.GetAttributeOfType<TelConfirmadoAttribute>();


        //        if (Attr is not null)
        //        {
        //            Status = Attr.DescricaoDoStatus;
        //        }

        //        return new WebControl("span", "badge badge-hist-status-" + ((int)Historico.Status).ToString()).InserirTexto(Status);

        //    }

        //    protected override THeader CriarHeader()
        //    {
        //        return new THeader(TableHeaderRow.Gerar("Telefone", "Status", "Data", "Operador", "Detalhes"));
        //    }

        //    protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        //    {
        //        DefaultConfigs.BordasEntreColunas = false;
        //        DefaultConfigs.BordasDeLinhas = false;

        //        return DefaultConfigs;
        //    }

        //    #endregion
    }
}
