using Pnukee.ERP.Web.Sys.Dev.Recall.Models;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls;

public interface IGridVeiculosInnerTable
{
    bool CheckSeRenderizaDoGrupo(StatusDeConvocacao GrupoStatus);
    void AdicionarDados(IGridVeiculosDataInnerTableSource Source);
    bool AdicionarBadgeRow { get; set; }
}

public interface IGridVeiculosDataInnerTableSource
{
    ConvocacaoDeGrupo[] ObterConvocacoesDoGrupo(StatusDeConvocacao GrupoStatus);
}