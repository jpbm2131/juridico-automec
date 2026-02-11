using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Pnukee.ERP.API.Inicializacao
{
    public class SwaggerParamsFlter : IOperationFilter
    {
        ///// <summary>
        ///// Applies the filter to the specified operation using the given context.
        ///// </summary>
        ///// <param name="operation">The operation to apply the filter to.</param>
        ///// <param name="context">The current operation filter context.</param>
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {



            //if (operation.Parameters == null)
            //    operation.Parameters = new List<OpenApiParameter>();

            //var B = operation.RequestBody;
            //operation.Parameters.Add(new OpenApiParameter
            //{
            //    Name = "x-customHeader",
            //    In = ParameterLocation.Header,
            //    Required = true,
            //    Schema = new OpenApiSchema
            //    {
            //        Type = "String"
            //    }
            //});
        }
    }
}
