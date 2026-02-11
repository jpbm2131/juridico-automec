namespace Pnukee.ERP.ErpMec.Recall.DTOs;

public class Contatos
{

    public Contatos()
    {

    }

    public Contatos(int ProprietarioID)
    {
        this.RefIDs.ProprietarioID = ProprietarioID;
    }

    private ObjRefIDs _RefIDs;

    public RegistroDeEmail[] Emails { get; set; }
    public RegistroDeTelefone[] Telefones { get; set; }


    public ObjRefIDs RefIDs => _RefIDs ??= new ObjRefIDs();

    public class ObjRefIDs
    {
        public int ProprietarioID { get; set; }
    }

}