using Pnukee.ERP.Core.Responses;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response;

public class ProcessoExiste : IResponseModel
{
    public bool Existe { get; set; }
}