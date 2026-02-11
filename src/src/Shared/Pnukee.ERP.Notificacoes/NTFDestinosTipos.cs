namespace Pnukee.ERP.Notificacoes;

public enum NTFDestinosTipos
{
    INDEFINIDO = 0,
    /// <summary>
    /// Manda para um ou mais operadores definidos
    /// </summary>
    OPERADOR = 1,
    /// <summary>
    /// Manda para os Admins de Clientes
    /// </summary>
    ADMINS = 2,
    /// <summary>
    /// Manda para um grupo do cliente
    /// </summary>
    GRUPO = 3,
    /// <summary>
    /// Manda para os operadores do cliente
    /// </summary>
    CLIENTE = 4,
    /// <summary>
    /// Manda para todos os operadores do sistema
    /// </summary>
    GLOBAL = 5,
    /// <summary>
    /// Manda para todos os operadores Gerenciais
    /// </summary>
    GERENCIAL = 6
}