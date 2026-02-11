
using Pnukee.ERP.Interfaces.BackEnd.Auth;

namespace Pnukee.ERP.Modulos.Identidades.Models.ResponseModels;

public class OperadorInfo : Operador
{
    public OperadorInfo(IOperador Operador) : base(Operador)
    {
    }
}