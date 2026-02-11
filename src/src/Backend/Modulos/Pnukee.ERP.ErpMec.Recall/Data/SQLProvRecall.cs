using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;

namespace Pnukee.ERP.ErpMec.Recall.Data;

internal static partial class SQLProvRecall
{

    public static ISQLProvider ObterConfigsDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "recall_configs";
        SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);

        return SQLBuilder;
    }


    public static ISQLProvider ObterArquivoInfoPeloID(SQLSelectBuilder SQLBuilder, int ArquivoID)
    {
        SQLBuilder.Tabela = "recall_arquivos";
        SQLBuilder.AdicionarFiltro("arquivoid", Comparadores.IGUAL, ArquivoID);

        return SQLBuilder;
    }

    public static string SalvarLocalizadoDoArquivo(int ArquivoID, string Localizador)
    {
        return $"UPDATE recall_arquivos SET localizador='{Localizador}' WHERE arquivoid={ArquivoID}";
    }


    public static ISQLProvider ObterTipoRecall(SQLSelectBuilder SQLBuilder, int TipoRecallID)
    {
        SQLBuilder.Tabela = "recall_tipos";
        SQLBuilder.AdicionarFiltro("recalltipoid", Comparadores.IGUAL, TipoRecallID);

        return SQLBuilder;
    }

    public static string ExcluirTipoRecall(int RecallTipoID)
    {
        return $"DELETE FROM recall_tipos where recalltipoid={RecallTipoID}";
    }

    public static ISQLProvider ChecarRecallExistePeloCodigo(string Codigo, int ClienteID, int IgnorarParaID)
    {
        var IgnoreStr = string.Empty;
        if (IgnorarParaID > 0)
        {
            IgnoreStr = "AND recallid <> " + IgnorarParaID;
        }

        Codigo = Codigo.ToUpperInvariant();
        return new SQLRaw($"SELECT COUNT(*) FROM recall_recalls WHERE UPPER(codigo)='{Codigo}' AND _clienteid={ClienteID} {IgnoreStr}");

    }

    public static string CriarMapeamentoDeArquivoParaRecall(int RecallID, int ArquivoID)
    {
        return $"INSERT INTO recall_recalls_arquivos_map (arquivoid, recallid) VALUES ({ArquivoID},{RecallID});";
    }

    public static string RemoverExpiracaoDosArquivos(int[] ArquivosIDs)
    {
        return $"UPDATE recall_arquivos SET expiracao=null,status={(int)ArquivoStoredStatus.ARMAZENADO_CONFIRMADO} WHERE arquivoid in ({string.Join(",", ArquivosIDs.Select(x => x.ToString()))});";

    }

    public static ISQLProvider ObterRecall(SQLSelectBuilder SQLBuilder, int RecallID)
    {
        SQLBuilder.Tabela = "recall_recalls";
        SQLBuilder.AdicionarFiltro("recallid", Comparadores.IGUAL, RecallID);

        return SQLBuilder;
    }

    public static ISQLProvider ObterRecallIdent(SQLSelectBuilder SQLBuilder, int RecallID)
    {
        SQLBuilder.Tabela = "recall_recalls";
        SQLBuilder.Colunas = "recallid,_clienteid,motivo,codigo";
        SQLBuilder.AdicionarFiltro("recallid", Comparadores.IGUAL, RecallID);

        return SQLBuilder;
    }



    public static string ObterUFDaCidade(string Cidade, string CEP)
    {
        Cidade = Cidade.RemoverAcentos().ToLowerInvariant().Replace("'", "''");

        return @$"
                SELECT
	                estado as uf
                FROM
	                cidades
                WHERE
	                lower(""cidade_sem_acento"") = '{Cidade}'
            ";

    }

    public static ISQLProvider ObterUltimosProprietariosDaLista(SQLSelectBuilder SQLBuilder, int ListaID)
    {

        return new SQLRaw(@$"

            SELECT * FROM recall_listas_proprietarios WHERE proprietarioid in (
            SELECT
	            MAX(proprietarioid) AS proprietarioid
            FROM
	            recall_listas_proprietarios as lp
		            INNER JOIN
	            recall_listas_chassis AS lc
	            ON 
		            lp.chassiid = lc.chassiid
            where lc.listaid= {ListaID}
            GROUP BY lp.chassiid)

        ");

    }


    public static ISQLProvider ObterEmailsDeProprietarios(SQLSelectBuilder SQLBuilder, IEnumerable<int> ProprietariosIDs)
    {
        SQLBuilder.Tabela = "recall_proprietarios_emails";
        SQLBuilder.AdicionarFiltro("proprietarioid", Comparadores.LISTADO, ProprietariosIDs.ToArray());
        return SQLBuilder;
    }


    public static string AlterarStatusDosChassis(int[] ChassisIDs, StatusDeVeiculo NovoStatus)
    {
        return $"UPDATE recall_listas_chassis set status={(int)NovoStatus} WHERE chassiid in ({ChassisIDs.ToSQLList()})";
    }

    public static string ExcluirRegistroDeConvocacaoDeCidade(int ListaID, string UF, string Cidade)
    {

        return $"DELETE FROM recall_listas_convocacoes_cidades WHERE listaid={ListaID} AND UPPER(uf)='{UF.ToUpperInvariant()}' AND LOWER(cidade)='{Cidade.Replace("'", "''").ToLowerInvariant()}'";

    }

    public static string AdicionarRegistroDeConvocacaoDeCidade(int ListaID, string UF, string Cidade)
    {
        return $"INSERT INTO recall_listas_convocacoes_cidades (listaid,uf,cidade) values ( {ListaID},'{UF.PadRight(2, ' ').Substring(0, 2).ToUpperInvariant()}','{Cidade.Replace("'", "''")}')";
    }


    public static ISQLProvider ObterDadosBasicosDoRecall(SQLSelectBuilder SQLBuilder, int RecallID)
    {
        SQLBuilder.Tabela = "recall_recalls";
        SQLBuilder.Colunas = "recallid,_clienteid,codigo,motivo,datacadastro,valor,bonus";
        SQLBuilder.AdicionarFiltro("recallid", Comparadores.IGUAL, RecallID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterChassisInfo(SQLSelectBuilder SQLBuilder, int RecallID, bool SomenteConvocacaoIniciada)
    {

        SQLBuilder.Tabela = "cns_recall_chassis_recall_listagem";
        SQLBuilder.AdicionarFiltro("recallid", Comparadores.IGUAL, RecallID);

        if (SomenteConvocacaoIniciada)
        {
            SQLBuilder.AdicionarFiltro("status", Comparadores.MAIOR_QUE, (int)StatusDeVeiculo.LISTADO);
        }
        return SQLBuilder;

    }

    public static ISQLProvider ObterChassiRef(SQLSelectBuilder SQLBuilder, int ChassiID)
    {

        SQLBuilder.Tabela = "cns_recall_chassiref";
        SQLBuilder.AdicionarFiltro("chassiid", Comparadores.IGUAL, ChassiID);
        return SQLBuilder;

    }

    public static ISQLProvider ObterRecallDeConvocacao(SQLSelectBuilder SQLBuilder, int RecallID)
    {
        SQLBuilder.Tabela = "cns_recall_convocacao";
        SQLBuilder.AdicionarFiltro("recallid", Comparadores.IGUAL, RecallID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterVeiculoDeConvocacao(SQLSelectBuilder SQLBuilder, int ConvocacaoID)
    {
        SQLBuilder.Tabela = "cns_chassi_x_convocacao";
        SQLBuilder.AdicionarFiltro("convocacaoid", Comparadores.IGUAL, ConvocacaoID);
        return SQLBuilder;
    }



    public static ISQLProvider ObterConvocacao(SQLSelectBuilder SQLBuilder, int ChassiID)
    {

        SQLBuilder.Tabela = "recall_convocacoes";
        SQLBuilder.AdicionarFiltro("chassiid", Comparadores.IGUAL, ChassiID);
        return SQLBuilder;

    }

    public static ISQLProvider ObterPrimeiroProprietarioDoChassi(SQLSelectBuilder SQLBuilder, int ChassiID)
    {
        SQLBuilder.Tabela = "recall_listas_proprietarios";
        SQLBuilder.AdicionarFiltro("chassiid", Comparadores.IGUAL, ChassiID);
        SQLBuilder.AdicionarClassificacao("datacadastro", TiposDeClassificacoes.ASCENDENTE);
        SQLBuilder.LimiteDeRegistros = 1;

        return SQLBuilder;
    }

    public static ISQLProvider ObterEnderecosDoProprietario(SQLSelectBuilder SQLBuilder, int ProprietarioID)
    {
        SQLBuilder.Tabela = "recall_listas_proprietarios_enderecos";
        SQLBuilder.AdicionarFiltro("proprietarioid", Comparadores.IGUAL, ProprietarioID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterTelefonesDoProprietario(SQLSelectBuilder SQLBuilder, int ProprietarioID)
    {
        SQLBuilder.Tabela = "recall_listas_proprietarios_tels";
        SQLBuilder.AdicionarFiltro("proprietarioid", Comparadores.IGUAL, ProprietarioID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterEmailsDoProprietario(SQLSelectBuilder SQLBuilder, int ProprietarioID)
    {
        SQLBuilder.Tabela = "recall_listas_proprietarios_emails";
        SQLBuilder.AdicionarFiltro("proprietarioid", Comparadores.IGUAL, ProprietarioID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterComunicacoesDaConvocacao(SQLSelectBuilder SQLBuilder, int ConvocacaoID)
    {
        SQLBuilder.Tabela = "cns_convocacoes_contatos";
        SQLBuilder.AdicionarFiltro("convocacaoid", Comparadores.IGUAL, ConvocacaoID);
        SQLBuilder.AdicionarClassificacao("contatoid", TiposDeClassificacoes.ASCENDENTE);

        return SQLBuilder;
    }

    public static ISQLProvider ObterCanaisDasComunicacoes(SQLSelectBuilder SQLBuilder, int[] ComunicacoesIDs)
    {
        SQLBuilder.Tabela = "recall_convocacoes_contatos_canais";
        SQLBuilder.AdicionarFiltro("contatoid", Comparadores.LISTADO, ComunicacoesIDs);
        return SQLBuilder;
    }

    public static ISQLProvider ObterStatusDaConvocacao(SQLSelectBuilder SQLBuilder, int ConvocacaoID, int ClienteID)
    {

        SQLBuilder.Tabela = "cns_recall_convocacoes_x_cliente_e_status";

        SQLBuilder.Colunas = "status";
        SQLBuilder.AdicionarFiltro("convocacaoid", Comparadores.IGUAL, ConvocacaoID);
        SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterCanalDeComunicacaoPeloID(SQLSelectBuilder SQLBuilder, int CanalID, int ConvocacaoID = 0)
    {

        SQLBuilder.Tabela = "recall_convocacoes_contatos_canais";
        SQLBuilder.AdicionarFiltro("canalid", Comparadores.IGUAL, CanalID);

        if (ConvocacaoID > 0)
        {
            SQLBuilder.Tabela = "cns_recall_convocacoes_contatos_canais_x_convocacoes";
            SQLBuilder.AdicionarFiltro("convocacaoid", Comparadores.IGUAL, ConvocacaoID);
        }

        return SQLBuilder;

    }

    public static ISQLProvider ObterConvocacaoPeloID(SQLSelectBuilder SQLBuilder, int ConvocacaoID)
    {
        SQLBuilder.Tabela = "recall_convocacoes";
        SQLBuilder.AdicionarFiltro("convocacaoid", Comparadores.IGUAL, ConvocacaoID);
        return SQLBuilder;
    }


    public static ISQLProvider ObterHistoricoDeCanais(SQLSelectBuilder SQLBuilder, int[] CanaisIDs)
    {

        SQLBuilder.Tabela = "recall_convocacoes_contatos_historico";
        SQLBuilder.AdicionarFiltro("contato_item_id", Comparadores.LISTADO, CanaisIDs);
        SQLBuilder.AdicionarClassificacao("data", TiposDeClassificacoes.ASCENDENTE);
        return SQLBuilder;
    }



    public static string AlterarStatusDaConvocacao(int ConvocacaoID, StatusDeConvocacao Status)
    {
        throw new NotImplementedException();
        //var DataConclusao = string.Empty;
        //if (Status == StatusDeConvocacao.EFETUADA)
        //{
        //    DataConclusao = ", datafim=now()";
        //}

        //return $"UPDATE recall_convocacoes set status={(int)Status} {DataConclusao} WHERE convocacaoid={ConvocacaoID}";
    }

    public static string RegistrarConvocacaoPesquisada(int ConvocacaoID)
    {
        return $"UPDATE recall_convocacoes set pesquisaefetuada=true WHERE convocacaoid={ConvocacaoID}";
    }

    public static ISQLProvider ObterStatusDeConvocacoesInfoDoRecall(SQLSelectBuilder SQLBuilder, int[] ChassisIDs)
    {
        SQLBuilder.Tabela = "recall_convocacoes";
        SQLBuilder.Colunas = "convocacaoid,chassiid,operadorid,status,datainicio";
        SQLBuilder.AdicionarFiltro("chassiid", Comparadores.LISTADO, ChassisIDs);

        return SQLBuilder;

    }

    public static ISQLProvider ValidarConvocacaoDoCliente(SQLSelectBuilder SQLBuilder, int ConvocacaoID, int ClienteID)
    {
        return new SQLRaw(@$"
                SELECT
	                count(*)
                FROM
	                recall_convocacoes
	                INNER JOIN
	                recall_listas_chassis
	                ON 
		                recall_convocacoes.chassiid = recall_listas_chassis.chassiid
	                INNER JOIN
	                recall_listas
	                ON 
		                recall_listas_chassis.listaid = recall_listas.listaid
                WHERE
	                recall_listas._clienteid = {ClienteID} AND
	                recall_convocacoes.convocacaoid = {ConvocacaoID}
        ");
    }

    public static string AlterarStatusDoVeiculoDaConvocacao(int ConvocacaoID, StatusDeVeiculo NovoStatus)
    {

        return $@"

UPDATE recall_listas_chassis set status = {(int)NovoStatus}  where chassiid = (
SELECT
	recall_listas_chassis.chassiid
FROM
	recall_listas_chassis
	INNER JOIN
	recall_convocacoes
	ON 
		recall_listas_chassis.chassiid = recall_convocacoes.chassiid
		where recall_convocacoes.convocacaoid  = {ConvocacaoID})

        ";

    }

    public static string SalvarStatusDoObjeto(int RegistroID, int Status, string Tabela, string CampoStatus, string CampoID)
    {
        return $"UPDATE {Tabela.ToLowerInvariant()} set {CampoStatus.ToLowerInvariant()}={(int)Status} WHERE {CampoID.ToLowerInvariant()}={RegistroID}";
    }
};