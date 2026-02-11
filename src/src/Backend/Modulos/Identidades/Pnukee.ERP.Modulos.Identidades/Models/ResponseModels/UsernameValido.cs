using Pnukee.ERP.Core.Responses;

namespace Pnukee.ERP.Modulos.Identidades.Models.ResponseModels
{
    public class UsernameValido : IResponseModel
    {
        public bool Valido { get; set; }
        public string Motivo { get; set; }
    }
}
