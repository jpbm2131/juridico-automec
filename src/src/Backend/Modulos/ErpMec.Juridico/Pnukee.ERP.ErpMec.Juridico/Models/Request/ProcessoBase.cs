using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Request
{

    public abstract class ProcessoBase
    {

        [Required]
        public string Numero { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int NaturezaID { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int UnidadeID { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int Unidade2ID { get; set; }

        public string Departamento { get; set; }
        public string FuncaoExercida { get; set; }
        public string Gerente { get; set; }
        /// <example>10000.01</example>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public decimal ValorDaCausa { get; set; }
        public string Motivos { get; set; }
        public string Comarca { get; set; }
        public string Vara { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int ProbabilidadeID { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int ResultadoProcessualID { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int StatusID { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int TipoID { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Andamento { get; set; }

    }
}
