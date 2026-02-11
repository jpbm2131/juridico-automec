using System.ComponentModel;

namespace Pnukee.ERP.Web.Modulos.Recall.Models;

public enum EstagiosDeConvocacao
{
    [Description("Não Iniciado")]
    NAO_INICIADO = 0,
    BUSCANDO_CONTATO = 1,
    CONTATO_EFETUADO = 2,
    FINALIZADO = 3
}