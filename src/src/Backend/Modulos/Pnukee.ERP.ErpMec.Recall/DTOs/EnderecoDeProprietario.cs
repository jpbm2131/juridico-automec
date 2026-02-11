using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.DTOs;

public class EnderecoDeProprietario : ObjetoIndexado
{
    private ObjRefIDs _RefIDs;

    public string Endereco { get; set; }
    public string Bairro { get; set; }
    public string Cidade { get; set; }
    public string CEP { get; set; }
    public string UF { get; set; }
    public string Complemento { get; set; }
    public bool Validado { get; set; }

    public ObjRefIDs RefIDs => _RefIDs ??= new ObjRefIDs();

    public bool EhValido
    {
        get
        {
            var Valido = !this.Endereco.IsNullOrEmpty();
            Valido = Valido || !this.Cidade.IsNullOrEmpty();
            Valido = Valido && !this.UF.IsNullOrEmpty();

            return Valido;
        }
    }


    public class ObjRefIDs
    {
        public int ProprietarioID { get; set; }
    }

}