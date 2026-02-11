using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.Interfaces.BackEnd.Auth;

namespace Pnukee.ERP.Modulos.Identidades.Models.ResponseModels;

public class Cliente : NomeIndex, IResponseModel
{
    public Cliente(IERPCliente Cliente) : base(Cliente)
    {

    }
}