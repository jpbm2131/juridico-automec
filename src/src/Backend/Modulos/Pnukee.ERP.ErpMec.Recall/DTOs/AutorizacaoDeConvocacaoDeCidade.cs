using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net.Cadastal.Locais;

namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    internal class AutorizacaoDeConvocacaoDeCidade : ObjetoIndexado
    {
        private ObjRefIDs _RefIDs;

        public string Cidade { get; set; }
        public UF UF { get; set; }


        public ObjRefIDs RefIDs => _RefIDs ??= new ObjRefIDs();
        public DateTime Data { get; set; }

        public class ObjRefIDs
        {
            public int ListaID { get; set; }
            public int OperadorID { get; set; }
        }

    }
}
