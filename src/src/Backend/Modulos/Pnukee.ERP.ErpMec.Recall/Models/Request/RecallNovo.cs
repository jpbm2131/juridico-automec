using Pnukee.ERP.Interfaces.Atributos;

namespace Pnukee.ERP.ErpMec.Recall.Models.Request
{
    public class RecallNovo : RecallBase
    {
        [Requerido]
        public DateTime DataInformativo { get; set; }

        public override DTOs.Recall ObterDTO()
        {
            var Ret = base.ObterDTO();
            Ret.DataInformativo = this.DataInformativo;
            return Ret;
        }

    }
}
