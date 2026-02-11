using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Juridico.DTOs;

public class ResultadoProcessual : ObjetoNomeIndex, IObjetoDeCliente
{
    #region Implementation of IObjetoDeCliente

    public int ClienteID { get; set; }
    public string TagBgColor { get; set; }
    public string TagFgColor { get; set; }

    #endregion
}