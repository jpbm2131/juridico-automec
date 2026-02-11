using Pnukee.ERP.Interfaces.Seguranca;

namespace Pnukee.ERP.Interfaces.BackEnd.Auth;

public interface ISessao
{

    public string Token { get; }
    public string SessaoID { get; }
    public IOperador Operador { get; }
    public IERPCliente Cliente { get; }
    public ClassesDeAcesso ClasseDeAcesso { get; }
    public bool RequerTrocaDeSenha { get; }
    public string[] Permissoes { get; }
    public string[] Proibicoes { get; }
}