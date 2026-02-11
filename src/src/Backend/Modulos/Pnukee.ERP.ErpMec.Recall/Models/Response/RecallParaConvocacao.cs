using Mapster;
using Pnukee.ERP.Core.Responses;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response
{
    public class RecallParaConvocacao : IResponseModel
    {
        public RecallParaConvocacao(DTOs.RecallParaConvocacao RecallParaConvocacao)
        {
            RecallParaConvocacao.Adapt(this);



        }

        public int RegistroID { get; set; }
        public string Codigo { get; set; }
        public string Motivo { get; set; }
        public int QuantVeiculos { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}
