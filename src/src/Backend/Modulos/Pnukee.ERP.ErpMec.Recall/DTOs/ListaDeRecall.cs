using Mapster;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    public class ListaDeRecall : ObjetoIndexado
    {
        private ObjRefIDs _RefIDs;
        public DateTime DataCadastro { get; set; }

        public ObjRefIDs RefIDs => _RefIDs ??= new ObjRefIDs();
        public StatusDeListaDeRecall Status { get; set; }


        public class ObjRefIDs
        {
            public int RecallID { get; set; }
            public int OperadorID { get; set; }
            public int ArquivoID { get; set; }
        }

        public void Assign(ListaDeRecall Lista)
        {
            Lista.Adapt(this);
        }

    }

}
