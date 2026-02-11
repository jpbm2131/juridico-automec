using System.ComponentModel;

namespace Pnukee.ERP.Interfaces.Seguranca;

public enum ClassesDeAcesso
{
    INDEFINIDO = 0,
    NORMAL = 1,
    OPERACIONAL = 5,
    [Description("Técnico")]
    TECNICO = 100
}