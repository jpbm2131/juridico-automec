using Pnukee.ERP.Globals.Kernel;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Interfaces.BackEnd.Apps;

public interface IIDentidadesApp : IModuloAPP
{
    RetornoDeOperacao<bool> AssociarSessaoAoCliente(int OperadorID, int ClienteID);
    RetornoDeOperacao<ISessao> ObterSessaoPeloToken(string Token);
    void Logoff(ISessao Sessao);
    IOperador[] ObterOperadoresDoCliente(int ClienteID);
    OperadorComPermissoes[] ObterOperadorsComPermissoesDoCliente(int ClienteID);
    RetornoDeOperacao<PerfilDeOperador> CriarPerfilDeOperador(PerfilDeOperador Perfil);
    public PerfilDeOperador[] ObterPerfisDoCliente(int ClienteID, string Modulo = null);

    PerfilDeOperador ObterPerfilDeOperadoresPeloID(int PerfilID, string Modulo = null);
    RetOk AlterarPermissaoDoPerfil(PerfilDeOperador Perfil, string Permissao, bool Habilidada);
    RetOk AlterarPerfilDeOperador(PerfilDeOperador Perfil);
    RetOk ExcluirPerfilDeOperador(PerfilDeOperador Perfil);
    DefinicoesDeOperador[] ObterDefinicoesDeOperadores(int ClienteID, string Modulo = null);
    RetornoDeOperacao<DefinicoesDeOperador> CadastrarOperador(NovoOperador Operador);
    Associacao ObterAssociacaoDoOperadro(int OperadorID, int ClienteID);
    RetOk ValidarUsername(string Email, int OperadorID);
    RetornoDeOperacao<DefinicoesDeOperador> SalvarOperador(int ClienteID, OperadorComPermissoes Operador, bool Bloqueado, string Email, int? PerfilID, bool EhEmailRedefinido, string Modulo);
}