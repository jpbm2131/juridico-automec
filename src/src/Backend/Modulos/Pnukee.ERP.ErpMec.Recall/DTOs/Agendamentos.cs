using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    public class Agendamento : ObjetoIndexado
    {
        private ObjRefIDs _RefIDs;
        public DateTime Data { get; set; }
        public DateTime DataAgendada { get; set; }
        public StatusDeAgendamento Status { get; set; }
        public bool Expirado => DataAgendada < DateTime.Now;
        public RegistroDeLog[] Logs { get; set; }

        public ObjRefIDs RefIDs => _RefIDs ??= new ObjRefIDs();
        public class ObjRefIDs
        {
            public int OperadorID { get; set; }
            public int ConvocacaoID { get; set; }
        }

    }
}
