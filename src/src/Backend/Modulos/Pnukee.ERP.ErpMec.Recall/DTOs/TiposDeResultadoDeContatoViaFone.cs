namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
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
        NAO_PROPRIETARIO = 53,
        DESCONHECE_PROPRIETARIO = 54

    }
}
