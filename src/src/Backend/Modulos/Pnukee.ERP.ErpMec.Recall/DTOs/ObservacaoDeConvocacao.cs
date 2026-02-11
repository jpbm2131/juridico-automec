using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    public class ObservacaoDeConvocacao : ObjetoIndexado
    {
        private ObjRefIDs _RefIDs;
        public DateTime Data { get; set; }
        public string Observacao { get; set; }


        public ObjRefIDs RefIDs => _RefIDs ??= new ObjRefIDs();

        public class ObjRefIDs
        {
            public int OperadorID { get; set; }
            public int ConvocacaoID { get; set; }
        }

    }
}
