using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Interfaces.BackEnd.Auth;

public interface IOperadorInfo : IObjetoIndexado
{
    bool Bloqueado { get; set; }
    DateTime UltimoLogon { get; set; }
    DateTime DataCadastro { get; set; }
    int OperadorID { get; set; }

}

public class PerfilAssociadoMap : ObjetoIndexado
{
    private ObjRefIDs _RefIDs;

    public ObjRefIDs RefIDs => _RefIDs ??= new ObjRefIDs();

    public class ObjRefIDs
    {
        public int OperadorID { get; set; }
        public int PerfilID { get; set; }

    }
}