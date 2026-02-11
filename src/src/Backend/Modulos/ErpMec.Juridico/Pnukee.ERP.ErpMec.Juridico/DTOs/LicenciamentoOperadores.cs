namespace Pnukee.ERP.ErpMec.Juridico.DTOs
{
    public class LicenciamentoOperadores
    {
        public int Totais { get; set; }
        public int EmUso { get; set; }
        public int Disponiveis => this.Totais - this.EmUso;
    }
}
