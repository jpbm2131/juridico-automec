using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.DTOs;

public class Convocacao : ObjetoIndexado
{
    private ObjRefIDs _RefIDs;

    public Convocacao()
    {
        this.Status = StatusDeConvocacao.NAO_INICIADO;
    }

    public StatusDeConvocacao Status { get; set; }
    public DateTime DataFim { get; set; }
    public DateTime DataInicio { get; set; }

    public ObjRefIDs RefIDs => _RefIDs ??= new ObjRefIDs();


    public class ObjRefIDs
    {
        public int VeiculoID { get; set; }
        public int OperadorID { get; set; }
        public int RecallID { get; set; }
    }
}