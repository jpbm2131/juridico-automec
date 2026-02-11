using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Juridico.DTOs
{
    public class NaturezaJuridica : ObjetoNomeIndex, IObjetoDeCliente
    {
        public int ClienteID { get; set; }
        public string TagBgColor { get; set; }
        public string TagFgColor { get; set; }

    }
}
