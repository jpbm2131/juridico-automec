using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.Code
{
    internal class Billing : ObjetoIndexado, IObjetoDeCliente
    {
        #region Implementation of IObjetoDeCliente

        public int ClienteID { get; set; }

        #endregion

        public DateTime Data { get; set; }
        public int VeiculoID { get; set; }
        public decimal Custo { get; set; }
        public decimal Valor { get; set; }
        public string Info { get; set; }
        public bool Consolidado { get; set; }
    }
}
