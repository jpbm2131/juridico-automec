using System.ComponentModel;

namespace Pnukee.ERP.ErpMec.Recall.DTOs;

public enum StatusDeConvocacao
{
    CONVOCACAO_NAO_LOCALIZADA = -1,
    //STATUS ESPECIAL DE QUANDO A CONVOCAÇÃO AINDA NÃO FOI INICIADA
    [Description("Não Iniciado")]
    NAO_INICIADO = 0,
    BUSCANDO_CONTATO = 1,
    [Description("Recall agendado")]
    AGENDADA = 2,
    /// <summary>
    /// Não localizado o proprietário
    /// </summary>
    [Description("Não Conclusível")]
    NAO_CONCLUSIVEL = 3,
    /// <summary>
    /// Recall feito na empresa
    /// </summary>
    [Description("Recall já executado (interno)")]
    JA_EFETUADA_INTERNO = 4,
    /// <summary>
    /// Recall feito em outra empresa
    /// </summary>
    [Description("Recall já executado (exgterno)")]
    JA_EFETUADA_EXTERNO = 5,
    /// <summary>
    /// Não houve interesse do proprietário
    /// </summary>
    SEM_INTERESSE = 6,
    /// <summary>
    /// O veículo está fora de circulação
    /// </summary>
    [Description("Veículo fora de circulação")]
    VEICULO_FORA_CIRCULACAO = 7,
    /// <summary>
    /// O recall foi efetuado
    /// </summary>
    RECALL_EFETUADO = 50

}