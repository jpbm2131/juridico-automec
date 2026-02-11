using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Interfaces.BackEnd.Auth;

public class DefinicoesDeOperador
{
    public OperadorComPermissoes Operador { get; }
    public IOperadorInfo OperadorInfo { get; }
    public string Email { get; }

    public ObjetoNomeIndex PerfilAssociado { get; }

    public DefinicoesDeOperador(OperadorComPermissoes Operador, IOperadorInfo OperadorInfo, string Email, ObjetoNomeIndex PerfilAssociado)
    {
        this.Operador = Operador;
        this.OperadorInfo = OperadorInfo;
        this.Email = Email;
        this.PerfilAssociado = PerfilAssociado;
    }
}