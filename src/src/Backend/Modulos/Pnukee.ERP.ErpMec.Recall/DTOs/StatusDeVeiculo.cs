using System.ComponentModel;

namespace Pnukee.ERP.ErpMec.Recall.DTOs;

public enum StatusDeVeiculo
{
    /// <summary>
    /// Representa o veiculo é extraido da lista, e registrado no banco
    /// </summary>
    LISTADO = 0,
    /// <summary>
    /// Representa o veículo que teve a convocação solicitada mas não iniciada ainda;
    /// </summary>
    [Description("Pendende de Convocação")]
    PENDENTE_CONVOCACAO = 1,
    /// <summary>
    /// Representa um veículo que está em processo de convocação
    /// </summary>
    [Description("Em Convocação")]
    EM_CONVOCACAO = 2,
    /// <summary>
    /// Representa um veículo que teve um agendamento após o processo de convocação
    /// </summary>
    AGENDADO = 3,
    /// <summary>
    /// Representa um veículo que não obteve sucesso na busca de convocação
    /// </summary>
    [Description("Não Localizado")]
    NAO_LOCALIZADO = 4,
    /// <summary>
    /// Representa um veículo que teve o recall efetuado internamente no cliente
    /// </summary>
    [Description("Recall Já Efetuado (Interno)")]
    RECALL_EFETUADO_INTERNO = 5,
    /// <summary>
    /// Representa um veículo que teve o recall efetuado externamente no cliente.
    /// </summary>
    [Description("Recall Já Efetuado (Externo)")]
    RECALL_EFETUADO_EXTERNO = 6,
    /// <summary>
    /// Representa um veículo um recall que foi explicitamente ignorado pelo proprietário
    /// </summary>
    RECALL_IGNORADO = 7,
    /// <summary>
    /// O veículo está fora de circulação
    /// </summary>
    [Description("Fora de Circulação")]
    FORA_CIRCULACAO = 8,

    /// <summary>
    /// O proprietário foi atualizado
    /// </summary>
    [Description("Proprietário Atualizado")]
    PROP_ATUALIZADO = 9,

    /// <summary>
    /// O proprietário foi atualizado (Sem Resultados)
    /// </summary>
    [Description("Proprietário Atualizado")]
    PROP_ATUALIZADO_NULL = 10
}