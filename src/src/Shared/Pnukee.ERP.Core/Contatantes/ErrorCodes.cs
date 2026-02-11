namespace Pnukee.ERP.Core.Contatantes
{
    public class ErrorCodes
    {

        public const int LIMITE_STORAGE_ATINGIDO = 1;
        public const int NENHUM_STORAGE_DISPONIVEL = 2;
        public const int STORAGE_ERROR = 3;
        public const int STORAGE_FILE_NOT_FOUND = 4;
        public const int PESQUISA_SEM_RESULTADOS = 5;
        /// <summary>
        /// OCorre quando uma lista está sendo gerada e o endepoint de criaçao de lista é chamado
        /// </summary>
        public const int EXCLUIR_LISTA_GERANDO = 6;
        /// <summary>
        /// OCorre quando uma lista já foi gerada e o endepoint de criaçao de lista é chamado
        /// </summary>
        public const int LISTA_INICIADA = 7;
        public const int CAMPO_LISTA_AUSENTE = 10;
        public const int INDICACAO_TEL_DUPLICADO = 15;
        public const int ERRO_GERAL = 500;
        public const int SEM_PERMISSAO = 403;
        public const int BAD_REQUEST = 400;

    }
}
