using System.Reflection;
using Amazon.Runtime.Internal.Transform;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Pnukee.ERP.Interfaces.BackEnd.Attributes;
using Pnukee.Framework.Net;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Pnukee.ERP.API.Inicializacao;

public class SwaggerResponseModelFlter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {

        var Attrs = context.ApiDescription.ActionDescriptor.EndpointMetadata;


        if (Attrs.Any(x => x is ResponseCodesAttribute))
        {
            if (Attrs.FirstOrDefault(x => x is ResponseCodesAttribute) is ResponseCodesAttribute Codes)
            {
                var Filtrados = operation.Responses.Where(x => Codes.ResponseCodes.Any(y => y.ToString().Equals(x.Key)));
                operation.Responses.Clear();

                Filtrados.ForIn(x => operation.Responses.Add(x));


                foreach (var Code in Codes.ResponseCodes)
                {
                    this.DefinirSchema(Code, operation, context);
                }
            }
        }



    }

    private void DefinirSchema(int Code, OpenApiOperation operation, OperationFilterContext context)
    {

        switch (Code)
        {
            case 200:
            case 201:
                Set200_201_Schema(Code, operation, context);
                break;
            case 400:
                Set400Schema(operation, context);
                break;
            case 401:
            case 403:
                Set401_403_Schema(Code, operation, context);
                break;
            case 404:
                Set404Schema(operation, context);
                break;
            case 406:
                Set406Schema(operation, context);
                break;
            case 500:
                Set500Schema(operation, context);
                break;
        }

    }

    private void Set404Schema(OpenApiOperation Operation, OperationFilterContext Context)
    {
        Context.SchemaRepository.TryLookupByType(typeof(FakeErro404), out var schema);

        schema ??= Context.SchemaGenerator.GenerateSchema(typeof(FakeErro400), Context.SchemaRepository);

        var Responses = Operation.Responses.Where(x => x.Key == "404").ToArray();
        if (Responses.Any())
        {
            foreach (var item in Responses)
            {
                if (item.Value.Description.IsNullOrEmpty())
                {
                    item.Value.Description = "Objeto não localizado";
                }
                item.Value.Content.ForIn(x =>
                {
                    x.Value.Schema = schema;
                    x.Value.Example = new OpenApiString(JsonConvert.SerializeObject(new FakeErro404()));
                });

            }
        } else
        {
            var content = new Dictionary<string, OpenApiMediaType>()
            {
                {"application/json", new OpenApiMediaType { Schema = schema } }
            };

            content["application/json"].Example = new OpenApiString(JsonConvert.SerializeObject(new FakeErro404()));


            Operation.Responses.Add("404", new OpenApiResponse
            {
                Content = content,
                Description = "Objeto não localizado",
            });
        }
    }

    private void Set400Schema(OpenApiOperation Operation, OperationFilterContext Context)
    {
        Context.SchemaRepository.TryLookupByType(typeof(FakeErro400), out var schema);

        schema ??= Context.SchemaGenerator.GenerateSchema(typeof(FakeErro400), Context.SchemaRepository);

        var Responses = Operation.Responses.Where(x => x.Key == "400").ToArray();
        if (Responses.Any())
        {
            foreach (var item in Responses)
            {
                if (item.Value.Description.IsNullOrEmpty())
                {
                    item.Value.Description = "Requisição inválida";
                }
                item.Value.Content.ForIn(x =>
                {
                    x.Value.Schema = schema;
                    x.Value.Example = new OpenApiString(JsonConvert.SerializeObject(new FakeErro400()));
                });

            }
        } else
        {
            var content = new Dictionary<string, OpenApiMediaType>()
                {
                    {"application/json", new OpenApiMediaType { Schema = schema } }
                };

            content["application/json"].Example = new OpenApiString(JsonConvert.SerializeObject(new FakeErro400()));


            Operation.Responses.Add("400", new OpenApiResponse
            {
                Content = content,
                Description = "Requisição inválida",
            });
        }


    }
    private void Set406Schema(OpenApiOperation Operation, OperationFilterContext Context)
    {
        Context.SchemaRepository.TryLookupByType(typeof(FakeErro406), out var schema);

        schema ??= Context.SchemaGenerator.GenerateSchema(typeof(FakeErro406), Context.SchemaRepository);

        var Responses = Operation.Responses.Where(x => x.Key == "406").ToArray();
        if (Responses.Any())
        {
            foreach (var item in Responses)
            {
                if (item.Value.Description.IsNullOrEmpty())
                {
                    item.Value.Description = "Não Aceito";
                }
                item.Value.Content.ForIn(x =>
                {
                    x.Value.Schema = schema;
                    x.Value.Example = new OpenApiString(JsonConvert.SerializeObject(new FakeErro406()));
                });

            }
        } else
        {
            var content = new Dictionary<string, OpenApiMediaType>()
                {
                    {"application/json", new OpenApiMediaType { Schema = schema } }
                };

            content["application/json"].Example = new OpenApiString(JsonConvert.SerializeObject(new FakeErro406()));


            Operation.Responses.Add("406", new OpenApiResponse
            {
                Content = content,
                Description = "Não Aceito",
            });
        }


    }
    private void Set500Schema(OpenApiOperation Operation, OperationFilterContext Context)
    {
        Context.SchemaRepository.TryLookupByType(typeof(FakeErro500), out var schema);
        schema ??= Context.SchemaGenerator.GenerateSchema(typeof(FakeErro500), Context.SchemaRepository);

        var Responses = Operation.Responses.Where(x => x.Key == "500").ToArray();
        if (Responses.Any())
        {
            foreach (var item in Responses)
            {
                if (item.Value.Description.IsNullOrEmpty())
                {
                    item.Value.Description = "Erro interno no servidor";
                }
                item.Value.Content.ForIn(x =>
                {
                    x.Value.Schema = schema;
                    x.Value.Example = new OpenApiString(JsonConvert.SerializeObject(new FakeErro500()));

                });
            }
        } else
        {
            var content = new Dictionary<string, OpenApiMediaType>()
                {
                    {"application/json", new OpenApiMediaType { Schema = schema } },

                };

            content["application/json"].Example = new OpenApiString(JsonConvert.SerializeObject(new FakeErro500()));

            Operation.Responses.Add("500", new OpenApiResponse
            {
                Content = content,
                Description = "Erro interno no servidor",
            });
        }


    }

    private void Set401_403_Schema(int Code, OpenApiOperation Operation, OperationFilterContext Context)
    {
        Context.SchemaRepository.TryLookupByType(typeof(FakeErro40X), out var schema);
        schema ??= Context.SchemaGenerator.GenerateSchema(typeof(FakeErro40X), Context.SchemaRepository);

        var Responses = Operation.Responses.Where(x => x.Key == Code.ToString()).ToArray();
        if (Responses.Any())
        {
            foreach (var item in Responses)
            {
                if (item.Value.Description.IsNullOrEmpty())
                {
                    item.Value.Description = (Code == 401) ? "Falha de autenticação" : "Sem autorização";
                }
                item.Value.Content.ForIn(x =>
                {
                    x.Value.Schema = schema;
                    x.Value.Example = new OpenApiString(JsonConvert.SerializeObject(new FakeErro40X(Code)));
                });
            }
        } else
        {
            var content = new Dictionary<string, OpenApiMediaType>()
                {
                    {"application/json", new OpenApiMediaType { Schema = schema } }
                };
            content["application/json"].Example = new OpenApiString(JsonConvert.SerializeObject(new FakeErro40X(Code)));
            Operation.Responses.Add(Code.ToString(), new OpenApiResponse
            {
                Content = content,
                Description = (Code == 401) ? "Falha de autenticação" : "Sem autorização"
            });
        }

    }
    private void Set200_201_Schema(int Code, OpenApiOperation Operation, OperationFilterContext Context)
    {


        var ReturnType = Context.MethodInfo.ReturnType;
        Context.SchemaRepository.TryLookupByType(ReturnType, out var schema);

        if (schema is null)
        {

            if (ReturnType.IsGenericType)
            {
                var T = ReturnType.GetTypeInfo().GenericTypeArguments[0];

                try
                {
                    var responseType = typeof(FakeResponse<>).MakeGenericType(T);
                    schema = Context.SchemaGenerator.GenerateSchema(responseType, Context.SchemaRepository);

                } catch (Exception e)
                {
                    var Err = e;
                }

            }
        }

        var Responses = Operation.Responses.Where(x => x.Key == Code.ToString()).ToArray();
        if (Responses.Any())
        {
            foreach (var item in Responses)
            {
                if (item.Value.Description.IsNullOrEmpty())
                {
                    item.Value.Description = (Code == 200) ? "Requisição efetuada com sucesso." : "Objeto criado com sucesso";
                }
                item.Value.Content.ForIn(x => x.Value.Schema = schema);
            }
        } else
        {
            var content = new Dictionary<string, OpenApiMediaType>()
            {
                {"application/json", new OpenApiMediaType { Schema = schema } }
            };


            Operation.Responses.Add(Code.ToString(), new OpenApiResponse
            {
                Content = content,
                Description = (Code == 200) ? "Requisição efetuada com sucesso." : "Objeto criado com sucesso",
            });

        }
    }


}
public class FakeResponse<T>
{
    public bool sucesso { get; set; }
    public T data { get; set; }
}
public class FakeErro400
{
    public FakeErro400()
    {

    }

    public bool sucesso => false;
    public string[] erro => new[] { "Informações de Erros" };
    public int status => 400;
}
public class FakeErro406
{
    public FakeErro406()
    {
        this.erro = new FakeErroInfo()
        {
            Error = "Motivo de não aceito",
            innerEx = false,
            TraceID = Guid.Empty.ToString(),
            uiMessage = null
        };
    }

    public bool sucesso => false;
    public FakeErroInfo erro { get; set; }
    public int status => 406;
}
public class FakeErro404
{
    public FakeErro404()
    {
        this.erro = new FakeErroInfo()
        {
            Error = "Objeto não localizado",
            innerEx = false,
            TraceID = Guid.Empty.ToString(),
            uiMessage = null
        };
    }

    public bool sucesso => false;
    public FakeErroInfo erro { get; set; }
    public int status => 404;
}
public class FakeErro40X
{
    public FakeErro40X(int Code)
    {
        this.status = Code;
        this.erro = new FakeErroInfo()
        {
            Error = (Code == 401) ? "Motivo da falha de autenticação" : "Motivo da falha de autorização",
            TraceID = Guid.Empty.ToString(),
            uiMessage = "[OPCIONAL] Mensagem de UI do erro. *Esta propriedade pode não estar disponível no objeto"
        };
    }

    public bool sucesso => false;
    public FakeErroInfo erro { get; }
    public int status { get; }
};

public class FakeErro500
{
    public FakeErro500()
    {
        this.erro = new FakeErroInfo()
        {
            Error = "Mensagem de erro ocorrida",
            innerEx = false,
            TraceID = Guid.NewGuid().ToString(),
            uiMessage = "[OPCIONAL] Mensagem de UI do erro. *Esta propriedade pode não estar disponível no objeto"
        };

    }

    public bool sucesso => false;
    public FakeErroInfo erro { get; set; }
    public int status => 500;
}
public class FakeErroInfo
{
    public string Error { get; set; }
    public string TraceID { get; set; }
    public bool innerEx { get; set; }
    public string uiMessage { get; set; }
}