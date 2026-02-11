using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.DTOs;

internal class AgendamentoInfo : ObjetoIndexado
{
    private ObjRefIDs _RefIDs;
    public string OS { get; set; }
    public decimal Valor { get; set; }

    public ObjRefIDs RefIDs => _RefIDs ??= new ObjRefIDs();

    public class ObjRefIDs
    {
        public int AgendamentoID { get; set; }
    }

}