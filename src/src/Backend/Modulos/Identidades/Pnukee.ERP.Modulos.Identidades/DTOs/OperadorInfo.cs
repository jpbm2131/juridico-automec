using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Modulos.Identidades.DTOs;



public class OperadorInfo : ObjetoIndexado, IOperadorInfo
{

    public bool Bloqueado { get; set; }
    public DateTime UltimoLogon { get; set; }
    public DateTime DataCadastro { get; set; }
    public int OperadorID { get; set; }



}