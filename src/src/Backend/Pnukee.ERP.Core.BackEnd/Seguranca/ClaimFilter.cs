using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Interfaces.Exceptions;

namespace Pnukee.ERP.Core.BackEnd.Seguranca;

public class ClaimFilter : IAuthorizationFilter
{
    private readonly Claim _Claim;

    public ClaimFilter(Claim Claim)
    {
        _Claim = Claim;
    }

    #region Implementation of IAuthorizationFilter

    public void OnAuthorization(AuthorizationFilterContext Context)
    {
        if (!ValidarClaimsDoOperador(Context.HttpContext, _Claim as ClaimEx))
        {
            Context.Result = new ResponseException<ExceptionReturn>(new NaoAutenticadoException("Não há permissão para acesso ao recurso"), 403, ErrorCodes.SEM_PERMISSAO, Context.HttpContext);
        }
    }

    public class ExceptionReturn : IResponseModel
    {
    }

    #endregion

    public static bool ValidarClaimsDoOperador(HttpContext Context, ClaimEx Claim)
    {

        if (Claim is null)
        {
            return false;
        }

        if (Context.User.Identity is not { IsAuthenticated: true })
        {
            return false;
        }


        var ClaimName = Claim.Type;

        if (!Claim.PermissaoMultipla)
        {
            var ClaimValue = Claim.Value;
            return Context.User.Claims.Any(x => x.Type.Equals(ClaimName, StringComparison.OrdinalIgnoreCase) && x.Value.Equals(ClaimValue, StringComparison.OrdinalIgnoreCase));
        }

        {
            var Permissoes = Claim.Value.Split(',');
            var Claims = Context.User.Claims.Where(x => x.Type.Equals(ClaimName, StringComparison.OrdinalIgnoreCase)).ToArray();

            if (Claim.Modo == ModosDeAgregacao.TODAS_AS_PERMISSOES)
            {

                foreach (var Permissao in Permissoes)
                {
                    if (!Claims.Any(x => x.Value.Equals(Permissao, StringComparison.OrdinalIgnoreCase)))
                    {
                        return false;
                    };

                    return true;
                }

            } else
            {
                foreach (var Permissao in Permissoes)
                {
                    if (Claims.Any(x => x.Value.Equals(Permissao, StringComparison.OrdinalIgnoreCase)))
                    {
                        return true;
                    };

                }

                return false;
            }
        }

        return false;

    }

    #region Implementation of IHttpContextProvider

    #endregion
}