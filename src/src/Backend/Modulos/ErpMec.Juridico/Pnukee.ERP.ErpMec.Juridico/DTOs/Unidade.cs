using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Juridico.DTOs
{
    public class Unidade : ObjetoNomeIndex, IObjetoDeCliente
    {
        public int ClienteID { get; set; }
    }
}
