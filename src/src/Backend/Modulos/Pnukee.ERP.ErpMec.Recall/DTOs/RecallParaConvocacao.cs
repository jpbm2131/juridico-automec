using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    public class RecallParaConvocacao : ObjetoIndexado, IObjetoDeCliente
    {
        public string Codigo { get; set; }
        public string Motivo { get; set; }
        public int QuantVeiculos { get; set; }

        #region Implementation of IObjetoDeCliente

        public int ClienteID { get; set; }
        public DateTime DataCadastro { get; set; }

        #endregion
    }
}
