using System;
using System.ComponentModel;
using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Models
{
    public class Convocacao : ObjetoIndexado
    {

        public StatusDeConvocacao Status { get; set; }
        public LogModelo<StatusDeConvocacao>[] Logs { get; set; }

        public DateTime DataFim { get; set; }
        public DateTime DataInicio { get; set; }
        public NomeIndex Operador { get; set; }

    }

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
        [Description("Recall já executado (externo)")]
        JA_EFETUADA_EXTERNO = 5,
        /// <summary>
        /// Não houve interesse do proprietário
        /// </summary>
        SEM_INTERESSE = 6,
        /// <summary>
        /// O veículo está fora de circulação
        /// </summary>
        [Description("Veículo Fora de Circulação")]
        VEICULO_FORA_CIRCULACAO = 7,
        /// <summary>
        /// O recall foi efetuado
        /// </summary>
        RECALL_EFETUADO = 50
    }

    public enum StatusDeProprietario
    {
        LISTADO = 0,
        PROCURANDO = 1,
        INDICADO = 2,
        DESCARTADO = 3,
        CONFIRMADO = 4,
        ATUALIZADO = 5,
        NAO_LOCALIZADO = 6,
        BUSCA_AUTORIZADA = 7
    }


    public enum StatusDeEmailDeProprietario
    {
        LISTADO = 0
    }
    public enum StatusDeVeiculo
    {
        /// <summary>
        /// Representa o veiculo é extraido da lista, e registrado no banco
        /// </summary>
        LISTADO = 0,
        /// <summary>
        /// Representa o veículo que teve a convocação solicitada mas não iniciada ainda;
        /// </summary>
        [Description("Pendente de Convocação")]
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
        [Description("Veículo Fora de Circulação")]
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

    public enum StatusDeTelefoneDeProprietario
    {
        LISTADO = 0,
        PROPRIETARIO_CONTATADO = 1,
        INVALIDO = 2,
        /// <summary>
        /// Este status é setado, quando um outro telefone do grupo invalida o número
        /// Exemplo: Se o telefone 1 descarta a necessidade de contato pelo telefone 2 - DESCARTADO.
        /// </summary>
        DESCARTADO = 3,
        INDICADO = 4,
        RETORNAR = 5,
        ATUALIZADO = 6,
        SEM_CONTATO = 7,
        [Description("Não é Proprietário")]
        NAO_PROPRIETARIO = 8
    }

    public enum TiposDeResultadoDeContatoViaFone
    {
        //Entre 1 e 50 são retornos Positivos
        //A partir de 51 são negativas
        INDEFINIDO = 0,
        INDICACAO_PROSSIVEL_PROPRIETARIO = 1,
        AGENDAMENTO = 2,
        RETORNAR_LIGACAO = 3,
        RECALL_EFETUADO_INTERNO = 4,
        RECALL_EFETUADO_EXTERNO = 5,
        SEM_INTERESSE_PROPRIETARIO = 6,
        VEICULO_FORA_CIRCULACAO = 7,
        TELEFONE_INVALIDO = 51,
        SEM_CONTATO = 52,
        NAO_PROPRIETARIO = 53

    }
    public enum StatusDeAgendamento
    {
        INDEFINIDO = 0,
        AGENDADO = 1,
        CONCLUIDO = 2,
        CANCELADO = 3
    }
}
