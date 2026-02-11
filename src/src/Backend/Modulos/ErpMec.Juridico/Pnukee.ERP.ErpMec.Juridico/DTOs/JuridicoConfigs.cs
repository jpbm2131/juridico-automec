using Pnukee.ERP.Interfaces.Gerais;

#pragma warning disable CS1591

namespace Pnukee.ERP.ErpMec.Juridico.DTOs;

public class JuridicoConfigs : ObjetoIndexado
{
    public int ClienteID { get; set; }
    public int LicOperadores { get; set; }
    public long EspacoEmDiscoContratado { get; set; }
    public int ExpiracaoDeArquivoMinutos { get; set; }
}