using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;

namespace Pnukee.ERP.Modulos.Identidades.Data;

public static class SQLProvAuth
{
    public static ISQLProvider ObterOperadorPeloUsername(SQLSelectBuilder SQLBuilder, string Username)
    {

        SQLBuilder.Tabela = "operadores";
        SQLBuilder.AdicionarFiltro("username", Comparadores.IGUAL, Username);

        return SQLBuilder;

    }

    public static ISQLProvider ObterHashDeSenhaDoOperador(SQLSelectBuilder SQLBuilder, int OperadorID)
    {
        SQLBuilder.Tabela = "operadores";
        SQLBuilder.Colunas = "senha";
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.IGUAL, OperadorID);

        return SQLBuilder;
    }

    public static ISQLProvider ObterOperadorInfo(SQLSelectBuilder SQLBuilder, int OperadorID)
    {
        SQLBuilder.Tabela = "cns_operadores_info";
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.IGUAL, OperadorID);

        return SQLBuilder;

    }

    public static ISQLProvider ObterClientePeloID(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "clientes_erp";
        SQLBuilder.AdicionarFiltro("cliente_erp_id", Comparadores.IGUAL, ClienteID);

        return SQLBuilder;
    }

    public static ISQLProvider ObterAssociacoesDoOperador(SQLSelectBuilder SQLBuilder, int OperadorID)
    {
        SQLBuilder.Tabela = "operadores_x_clientes_map";
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.IGUAL, OperadorID);

        return SQLBuilder;
    }

    public static ISQLProvider ObterOperadoresDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        return new SQLRaw(@$"
                    SELECT
	                    operadores.*
                    FROM
	                    operadores
	                    INNER JOIN
	                    operadores_x_clientes_map
	                    ON 
		                    operadores.operadorid = operadores_x_clientes_map.operadorid
                    WHERE
                        operadores_x_clientes_map.cliente_erp_id = {ClienteID}

            ");
    }

    public static ISQLProvider ObterAssociacoesDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
    {

        SQLBuilder.Tabela = "operadores_x_clientes_map";
        SQLBuilder.AdicionarFiltro("cliente_erp_id", Comparadores.IGUAL, ClienteID);

        return SQLBuilder;

    }
    public static ISQLProvider ObterPerfisDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID, string Modulo = null)
    {

        SQLBuilder.Tabela = "perfis_operadores";
        SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);

        if (!Modulo.IsNullOrEmpty())
        {
            SQLBuilder.AdicionarFiltro("modulo", Comparadores.IGUAL, Modulo);
        }

        return SQLBuilder;

    }

    public static ISQLProvider ObterPerfilDeOperadoresPeloID(SQLSelectBuilder SQLBuilder, int PerfilID, string Modulo)
    {
        SQLBuilder.Tabela = "perfis_operadores";
        SQLBuilder.AdicionarFiltro("perfilid", Comparadores.IGUAL, PerfilID);

        if (!Modulo.IsNullOrEmpty())
        {
            SQLBuilder.AdicionarFiltro("modulo", Comparadores.IGUAL, Modulo);
        }

        return SQLBuilder;
    }

    public static ISQLProvider ObterOperadoresDoPerfil(SQLSelectBuilder SQLBuilder, int PerfilID)
    {
        SQLBuilder.Tabela = "cns_operadores_perfis";
        SQLBuilder.AdicionarFiltro("perfilid", Comparadores.IGUAL, PerfilID);

        return SQLBuilder;
    }

    public static string SalvarPermissoesDoOperador(OperadorComPermissoes Operador, int ClienteID, bool SalvarProibicoes = false)
    {
        var Perm = Operador.Permissoes ?? Array.Empty<string>();
        var Proib = Operador.Proibicoes ?? Array.Empty<string>();

        var sPermissoes = string.Join(',', Perm);
        var sProibicoes = string.Join(',', Proib);

        if (!SalvarProibicoes)
        {
            return $"UPDATE operadores_x_clientes_map SET permissoes = '{sPermissoes}' WHERE operadorid={Operador.RegistroID} AND cliente_erp_id={ClienteID};";
        } else
        {
            return $"UPDATE operadores_x_clientes_map SET permissoes = '{sPermissoes}', proibicoes = '{sProibicoes}' WHERE operadorid={Operador.RegistroID} AND cliente_erp_id={ClienteID};";
        }


    }

    public static string ExcluirPerfilDeOperador(int PerfilID)
    {
        return "DELETE FROM perfis_operadores WHERE perfilid=" + PerfilID;
    }

    public static ISQLProvider ObterInformacoesDeOperadoresDosIDs(SQLSelectBuilder SQLBuilder, int[] IDs)
    {
        SQLBuilder.Tabela = "operadores_info";
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.LISTADO, IDs);

        return SQLBuilder;
    }

    public static ISQLProvider ObterEmailsDeOperadoresPelosIDs(SQLSelectBuilder SQLBuilder, int[] IDs)
    {

        SQLBuilder.Tabela = "operadores";
        SQLBuilder.Colunas = "operadorid,username";
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.LISTADO, IDs);

        return SQLBuilder;

    }

    public static ISQLProvider ObterPerfisAssociados(SQLSelectBuilder SQLBuilder, int ClienteID, int[] OperadorIDs, string Modulo)
    {
        SQLBuilder.Tabela = "cns_perfils_x_operadores_map";
        SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
        SQLBuilder.AdicionarFiltro("modulo", Comparadores.IGUAL, Modulo.ToLowerInvariant());
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.LISTADO, OperadorIDs);

        return SQLBuilder;

    }

    public static ISQLProvider ConfirmarEmailUnico(SQLSelectBuilder SQLBuilder, string Email, int IgnorarParaID)
    {
        SQLBuilder.Tabela = "operadores";
        SQLBuilder.AdicionarFiltro("username", Comparadores.IGUAL, Email.ToLowerInvariant());
        if (IgnorarParaID > 0)
        {
            SQLBuilder.AdicionarFiltro("operadorid", Comparadores.DIFERENTE, IgnorarParaID);
        }

        SQLBuilder.AdicionarColunaDeContagem("quant");

        return SQLBuilder;
    }

    public static string ObterQuantOperadorIDxPerfilIDMap(int OperadorID, int PerfilID)
    {
        return $"SELECT COUNT(*) from operadores_x_perfis_map WHERE operadorid={OperadorID} AND perfilid={PerfilID}";
    }

    public static string MapearPerfilParaOperador(int OperadorID, int PerfilID)
    {
        return $"INSERT INTO operadores_x_perfis_map (operadorid,perfilid) VALUES ({OperadorID},{PerfilID})";
    }

    public static ISQLProvider ObterUsernameDoOperador(SQLSelectBuilder SQLBuilder, int OperadorID)
    {
        SQLBuilder.Tabela = "operadores";
        SQLBuilder.Colunas = "username";
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.IGUAL, OperadorID);

        return SQLBuilder;
    }

    public static string ResetarSenha(int OperadorID, string HashSenha)
    {

        return $"UPDATE operadores SET senha='{HashSenha}', reset_senha=true WHERE operadorid={OperadorID};";
    }

    public static string AtualizarEmail(int OperadorID, string Email)
    {
        return $"UPDATE operadores SET username='{Email.ToLowerInvariant()}' WHERE operadorid={OperadorID}";
    }

    public static string AlterarSenhaDoOperador(int OperadorID, string HashSenha)
    {
        return $"UPDATE operadores SET senha='{HashSenha}', reset_senha=false WHERE operadorid={OperadorID}";
    }

    public static string RegistrarLogon(int OperadorID)
    {
        return $"UPDATE operadores_info SET ultimologon=now() WHERE operadorid={OperadorID}";
    }
}