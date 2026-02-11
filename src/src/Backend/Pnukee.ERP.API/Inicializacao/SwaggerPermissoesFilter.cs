using System.Text;
using Microsoft.OpenApi.Models;
using Pnukee.ERP.Core.BackEnd.Seguranca;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.Framework.Net;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Pnukee.ERP.API.Inicializacao
{
    public class SwaggerPermissoesFilter : IOperationFilter
    {
        private readonly PermissaoInfo[] _Permissoes;

        public SwaggerPermissoesFilter()
        {
            _Permissoes = ObterTodasAsPermissoesDoSistema();
        }

        private PermissaoInfo[] ObterTodasAsPermissoesDoSistema()
        {
            var types = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(p => typeof(IPermissaoSource).IsAssignableFrom(p) && !(p.IsAbstract || p.IsInterface));

            var Instances = types.Select(x => Activator.CreateInstance(x));

            List<PermissaoInfo> Permissoes = new();

            foreach (IPermissaoSource instance in Instances)
            {
                Permissoes.AddRange(instance.ObterListaDePermissoes());
            }

            return Permissoes.ToArray();
        }
        #region Implementation of IOperationFilter

        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {

            var ApiDescription = context.ApiDescription.ActionDescriptor;
            var EndPointsMetaData = ApiDescription.EndpointMetadata;


            var T = EndPointsMetaData.Where(x => x is PermissaoAttribute).ToArray();
            if (!T.Any()) return;

            var Attr = T.FirstOrDefault() as PermissaoAttribute;
            var SB = new StringBuilder();

            if (!Attr.PermissaoMultipla)
            {
                SB.Append($"Permissão requerida: <strong>{ObterPermissao(Attr.ClaimValue)}</strong>");

            } else
            {
                SB.Append($"Permissões requeridas: ");

                var Permissoes = Attr.ClaimValue.Split(',');
                var IDx = Permissoes.Length;

                foreach (var P in Permissoes)
                {
                    SB.Append($"<strong>{P}</strong>");

                    IDx--;
                    if (IDx > 0)
                    {
                        SB.Append((Attr.Modo == ModosDeAgregacao.TODAS_AS_PERMISSOES) ? " e " : " ou ");
                    }


                }
            }

            if (operation.Description.IsNullOrEmpty())
            {
                operation.Description = SB.ToString();

            } else
            {
                operation.Description += "<p>" + SB.ToString() + "</p>";
            }



        }

        private string ObterPermissao(string Permissao)
        {
            var P = _Permissoes.FirstOrDefault(x => x.Permissao.Equals(Permissao, StringComparison.OrdinalIgnoreCase));
            if (P is null)
            {
                return Permissao;
            }

            return P.Nome;
        }

        #endregion
    }
}
