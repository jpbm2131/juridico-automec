using Pnukee.ERP.Interfaces;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;

namespace Pnukee.ERP.ErpMec.Juridico.Data;

public static class SQLProvJuridico
{
    public static ISQLProvider ObterNaturezasJuridicasDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "juridico_naturezas";
        SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
        SQLBuilder.AdicionarClassificacao("natureza", TiposDeClassificacoes.ASCENDENTE);

        return SQLBuilder;


    }

    public static ISQLProvider ObterNaturezaJuridica(SQLSelectBuilder SQLBuilder, int RegistroID)
    {

        SQLBuilder.Tabela = "juridico_naturezas";
        SQLBuilder.AdicionarFiltro("naturezajuridicaid", Comparadores.IGUAL, RegistroID);

        return SQLBuilder;



    }

    public static string ExcluirNaturezaJuridica(int RegistroID)
    {
        return $"DELETE FROM juridico_naturezas where naturezajuridicaid={RegistroID}";
    }

    public static ISQLProvider ObterUnidadesDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "juridico_unidades";
        SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
        SQLBuilder.AdicionarClassificacao("unidade", TiposDeClassificacoes.ASCENDENTE);

        return SQLBuilder;
    }

    public static ISQLProvider ObterUnidade(SQLSelectBuilder SQLBuilder, int UnidadeID)
    {
        SQLBuilder.Tabela = "juridico_unidades";
        SQLBuilder.AdicionarFiltro("unidadeid", Comparadores.IGUAL, UnidadeID);

        return SQLBuilder;
    }

    public static string ExcluirUnidade(int UnidadeID)
    {
        return $"DELETE FROM juridico_unidades where unidadeid={UnidadeID}";
    }


    public static ISQLProvider ObterProbabilidadesDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "juridico_probabilidades";
        SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
        SQLBuilder.AdicionarClassificacao("probabilidadeid", TiposDeClassificacoes.ASCENDENTE);

        return SQLBuilder;
    }
    public static ISQLProvider ObterStatusDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "juridico_status";
        SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
        SQLBuilder.AdicionarClassificacao("statusid", TiposDeClassificacoes.ASCENDENTE);

        return SQLBuilder;
    }
    public static ISQLProvider ObterProbabilidade(SQLSelectBuilder SQLBuilder, int ProbID)
    {
        SQLBuilder.Tabela = "juridico_probabilidades";
        SQLBuilder.AdicionarFiltro("probabilidadeid", Comparadores.IGUAL, ProbID);

        return SQLBuilder;
    }

    public static string ExcluirProbabilidade(int ProbID)
    {
        return $"DELETE FROM juridico_probabilidades where probabilidadeid={ProbID}";
    }

    public static ISQLProvider ObterResultadosProcessuaisDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "juridico_resultados";
        SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
        SQLBuilder.AdicionarClassificacao("resultado", TiposDeClassificacoes.ASCENDENTE);

        return SQLBuilder;
    }

    public static ISQLProvider ObterResultadoProcessual(SQLSelectBuilder SQLBuilder, int ResultadoProcessualID)
    {
        SQLBuilder.Tabela = "juridico_resultados";
        SQLBuilder.AdicionarFiltro("resultadoid", Comparadores.IGUAL, ResultadoProcessualID);

        return SQLBuilder;
    }

    public static string ExcluirResultadoProcessual(int ResultadoProcessualID)
    {
        return $"DELETE FROM juridico_resultados where resultadoid={ResultadoProcessualID}";
    }


    public static ISQLProvider ObterConfigsDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "juridico_configs";
        SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);

        return SQLBuilder;
    }

    public static ISQLProvider ObterEspacoUtilizado(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        return new SQLRaw($"Select COALESCE(sum(tamanho),0) as espaco_utilizado, count(*) arquivos from juridico_processos_arquivos where _clienteid={ClienteID} AND status={(int)ArquivoStoredStatus.ARMAZENADO_CONFIRMADO}");
    }

    public static ISQLProvider ObterArquivoInfoPeloID(SQLSelectBuilder SQLBuilder, int ArquivoID)
    {
        SQLBuilder.Tabela = "juridico_processos_arquivos";
        SQLBuilder.AdicionarFiltro("arquivoid", Comparadores.IGUAL, ArquivoID);

        return SQLBuilder;
    }

    public static string ExcluirRegistroDeArquivo(int ArquivoID)
    {
        return "DELETE from juridico_processos_arquivos where arquivoid=" + ArquivoID;
    }

    public static string RemoverExpiracaoDosArquivos(int[] ArquivosIDs)
    {

        return $"UPDATE juridico_processos_arquivos SET expiracao=null, status={(int)ArquivoStoredStatus.ARMAZENADO_CONFIRMADO} WHERE arquivoid in ({string.Join(",", ArquivosIDs.Select(x => x.ToString()))});";

    }

    public static string CriarMapeamentoDeArquivoParaProcesso(int ProcessoID, int ArquivoID)
    {
        return $"INSERT INTO juridico_processos_arquivos_map (arquivoid, processoid) VALUES ({ArquivoID},{ProcessoID});";
    }

    public static ISQLProvider ObterArquivosInfoDoProcesso(SQLSelectBuilder SQLBuilder, int ProcessoID)
    {
        return new SQLRaw(@$"
            SELECT
	            juridico_processos_arquivos.*
            FROM
	            juridico_processos_arquivos
	            INNER JOIN
	            juridico_processos_arquivos_map
	            ON 
		            juridico_processos_arquivos.arquivoid = juridico_processos_arquivos_map.arquivoid
            WHERE
		            juridico_processos_arquivos_map.processoid = {ProcessoID}
        ");
    }

    public static string ObterQuantProcsPeloNumero(string ProcessoNumero, int ClienteID, int IgnorarParaID)
    {
        var IgnoreStr = string.Empty;
        if (IgnorarParaID > 0)
        {
            IgnoreStr = "AND processoid <> " + IgnorarParaID;
        }

        return $"SELECT COUNT(*) FROM juridico_processos WHERE numero='{ProcessoNumero}' AND _clienteid={ClienteID} {IgnoreStr}";

    }

    public static ISQLProvider ObterProcesso(SQLSelectBuilder SQLBuilder, int ProcessoID)
    {
        SQLBuilder.Tabela = "juridico_processos";
        SQLBuilder.AdicionarFiltro("processoid", Comparadores.IGUAL, ProcessoID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterPartesDoProcesso(SQLSelectBuilder SQLBuilder, int ProcessoID)
    {

        SQLBuilder.Tabela = "juridico_processos_partes";
        SQLBuilder.AdicionarFiltro("processoid", Comparadores.IGUAL, ProcessoID);
        return SQLBuilder;

    }

    public static ISQLProvider ObterAudienciasDoProcesso(SQLSelectBuilder SQLBuilder, int ProcessoID)
    {
        SQLBuilder.Tabela = "juridico_processos_audiencias";
        SQLBuilder.AdicionarFiltro("processoid", Comparadores.IGUAL, ProcessoID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterPedidosDoProcesso(SQLSelectBuilder SQLBuilder, int ProcessoID)
    {
        SQLBuilder.Tabela = "juridico_pedidos";
        SQLBuilder.AdicionarFiltro("processoid", Comparadores.IGUAL, ProcessoID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterProcessoRef(SQLSelectBuilder SQLBuilder, int ProcessoID)
    {
        SQLBuilder.Tabela = "juridico_processos";
        SQLBuilder.AdicionarFiltro("processoid", Comparadores.IGUAL, ProcessoID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterProcessoRefPeloArquivo(SQLSelectBuilder SQLBuilder, int ArquivoID)
    {

        SQLBuilder.Tabela = "cns_procref_x_arquivoid";
        SQLBuilder.AdicionarFiltro("arquivoid", Comparadores.IGUAL, ArquivoID);
        return SQLBuilder;

    }

    public static string ExcluirPartesOrfans(int ProcessoID, int[] IDsMantidos)
    {
        return $"DELETE FROM juridico_processos_partes where parteid NOT IN ({IDsMantidos.ToSQLList()}) AND processoid={ProcessoID}";
    }

    public static string ExcluirPedidosOrfaos(int ProcessoID, int[] IDsMantidos)
    {
        return $"DELETE FROM juridico_pedidos where pedidoid NOT IN ({IDsMantidos.ToSQLList()}) AND processoid={ProcessoID}";
    }

    public static string ExcluirAudienciasOrfans(int ProcessoID, int[] IDsMantidos)
    {
        return $"DELETE FROM juridico_processos_audiencias where audienciaid NOT IN ({IDsMantidos.ToSQLList()}) AND processoid={ProcessoID}";
    }

    public static ISQLProvider ObterProcesosDeListagem(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "cns_processos_listagem";
        SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
        return SQLBuilder;

    }

    public static ISQLProvider ObterTodasAsPartesDeProcessoDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "cns_juridico_partes_clientes";
        SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterStatus(SQLSelectBuilder SQLBuilder, int StatusID)
    {
        SQLBuilder.Tabela = "juridico_status";
        SQLBuilder.AdicionarFiltro("statusid", Comparadores.IGUAL, StatusID);

        return SQLBuilder;
    }

    public static string ExcluirStatus(int StatusID)
    {
        return $"DELETE FROM juridico_status where statusid={StatusID}";
    }

    public static ISQLProvider ObterTiposDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "juridico_tipos";
        SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
        SQLBuilder.AdicionarClassificacao("tipoid", TiposDeClassificacoes.ASCENDENTE);

        return SQLBuilder;
    }

    public static ISQLProvider ObterTipo(SQLSelectBuilder SQLBuilder, int TipoID)
    {
        SQLBuilder.Tabela = "juridico_tipos";
        SQLBuilder.AdicionarFiltro("tipoid", Comparadores.IGUAL, TipoID);

        return SQLBuilder;
    }
    public static string ExcluirTipo(int TipoID)
    {
        return $"DELETE FROM juridico_tipos where tipoid={TipoID}";
    }

    public static string ChecarSeExiste(string Numero, int ClienteID)
    {

        Numero = Numero.Replace("'", "''");
        return $"Select count(*) from juridico_processos where numero='{Numero}' and _clienteid={ClienteID}";

    }
}