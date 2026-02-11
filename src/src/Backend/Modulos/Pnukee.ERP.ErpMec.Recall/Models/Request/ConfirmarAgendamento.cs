using Pnukee.ERP.ErpMec.Recall.DTOs;

namespace Pnukee.ERP.ErpMec.Recall.Models.Request
{
    public class ConfirmarAgendamento
    {
        public string OS { get; set; }
        public decimal Valor { get; set; }

        internal AgendamentoInfoDados ToDTO()
        {

            return new AgendamentoInfoDados()
            {
                OS = this.OS,
                Valor = this.Valor
            };

        }
    }
}
