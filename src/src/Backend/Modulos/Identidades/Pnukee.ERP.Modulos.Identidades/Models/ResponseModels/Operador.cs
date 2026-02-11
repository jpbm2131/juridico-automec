using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.Interfaces.BackEnd.Auth;

namespace Pnukee.ERP.Modulos.Identidades.Models.ResponseModels;

public class Operador : NomeIndex
{
    public Operador(IOperador Operador) : base(Operador)
    {
    }

}