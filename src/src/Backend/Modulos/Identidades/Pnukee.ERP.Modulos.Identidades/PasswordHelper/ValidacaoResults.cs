namespace Pnukee.ERP.Modulos.Identidades.PasswordHelper
{
    public enum ValidacaoResults
    {
        INVALIDO,
        VALIDO,
        //Ocorre quando as credenciais são válidas, porém necessita o update do hash no banco de dados.  
        VALIDO_DESATUALIZADO,
    }
}