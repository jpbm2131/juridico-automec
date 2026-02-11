using Pnukee.ERP.Interfaces.Atributos;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Request
{
    public class NovaAudiencia
    {
        /// <example>2023-02-24T00:00:00.000Z</example>
        public DateTime Data { get; set; }

        /// <example>00:00</example>
        [Hora]
        public string Hora { get; set; }
    }
}
