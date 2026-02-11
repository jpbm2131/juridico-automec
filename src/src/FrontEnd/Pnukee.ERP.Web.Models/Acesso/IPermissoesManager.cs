namespace Pnukee.ERP.Web.Models.Acesso;

public interface IPermissoesManager
{
    public string[] Permissoes { get; set; }
    public string[] Proibicoes { get; set; }
    bool ChecarProibicao(string[] Permissoes);
    bool ChecarProibicao(string Permissao);
    bool ChecarPermissao(string[] Permissoes);
    bool ChecarPermissao(string Permissao);
}