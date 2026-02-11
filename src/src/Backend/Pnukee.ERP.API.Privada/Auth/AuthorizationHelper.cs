//using Microsoft.AspNetCore.Authorization;

//namespace Pnukee.ERP.API.Privada.Auth
//{
//    public class PermissaoNecessaria : IAuthorizationRequirement
//    {
//        public PermissaoNecessaria(string Permissao)
//        {
//            this.Permissao = Permissao;
//        }

//        public string Permissao { get; }
//    }

//    public class PermissaoHandler : AuthorizationHandler<PermissaoNecessaria>
//    {
//        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissaoNecessaria requirement)
//        {
//            if (context.User.HasClaim(x => x.Type.Equals("Permissao") && x.Value.Equals(requirement.Permissao)))
//            {
//                context.Succeed(requirement);
//            }

//            return Task.CompletedTask;
//        }
//    }
//}