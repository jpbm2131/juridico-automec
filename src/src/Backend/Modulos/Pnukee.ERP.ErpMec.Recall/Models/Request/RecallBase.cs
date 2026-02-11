using Mapster;
using Newtonsoft.Json;
using Pnukee.ERP.Interfaces.Atributos;

namespace Pnukee.ERP.ErpMec.Recall.Models.Request
{
    public abstract class RecallBase
    {
        [Requerido]
        public string Codigo { get; set; }

        [Requerido]
        public string Motivo { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int TipoID { get; set; }

        /// <example>10000.01</example>
        [Requerido]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public decimal Valor { get; set; }


        /// <example>10000.01</example>
        [Requerido]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public decimal Bonus { get; set; }

        public string Observacoes { get; set; }

        [Requerido]
        public string InstrucoesTecnicasHtml { get; set; }

        [Requerido]
        public string InstrucoesConvocacaoHtml { get; set; }

        [Requerido]
        public bool Ativo { get; set; }

        public string[] ArquivosCodes { get; set; }

        public virtual DTOs.Recall ObterDTO()
        {

            var Ret = new DTOs.Recall();
            this.Adapt(Ret);
            return Ret;

        }
    }

}
