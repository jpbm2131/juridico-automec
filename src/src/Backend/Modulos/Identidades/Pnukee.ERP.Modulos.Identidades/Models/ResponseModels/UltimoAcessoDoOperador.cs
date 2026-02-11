using Pnukee.ERP.Core.Responses;

namespace Pnukee.ERP.Modulos.Identidades.Models.ResponseModels
{
    public class UltimoAcessoDoOperador : IResponseModel
    {
        public string UltimoAcesso { get; set; }
        public string Textual { get; set; }
    }
}
