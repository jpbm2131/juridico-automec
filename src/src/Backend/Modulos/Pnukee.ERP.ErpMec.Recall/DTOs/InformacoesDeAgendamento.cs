namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    public class InformacoesDeAgendamento
    {
        private ObjRefIDs _RefIDs;
        public string OS;

        public DateTime DataAgendamento { get; set; }

        public ObjRefIDs RefIDs => _RefIDs ??= new ObjRefIDs();
        public decimal Valor { get; set; }

        public class ObjRefIDs
        {
            public int ConvocacaoID { get; set; }
        }

    }
}
