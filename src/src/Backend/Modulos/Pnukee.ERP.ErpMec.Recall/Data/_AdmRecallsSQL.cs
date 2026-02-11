using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;

namespace Pnukee.ERP.ErpMec.Recall.Data
{
    internal static partial class SQLProvRecall
    {
        public static ISQLProvider ObterRecallsDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
        {
            SQLBuilder.Tabela = "recall_recalls";
            SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
            SQLBuilder.AdicionarClassificacao("datacadastro", TiposDeClassificacoes.ASCENDENTE);

            return SQLBuilder;
        }

        public static ISQLProvider ObterStatusDaListaDeRecal(int RecallID)
        {
            return new SQLRaw(@$"SELECT status FROM recall_listas where recallid={RecallID} order by listaid limit 1;");
        }

        public static string ExcluirListaAtual(RecallIdent Recall)
        {
            return $"DELETE FROM recall_listas where recallid={Recall.RegistroID}";
        }


        public static string AlterarStatusDaLista(int ListaID, StatusDeListaDeRecall Status)
        {
            return $"UPDATE recall_listas set status={(int)Status} WHERE ListaID={ListaID}";
        }

        public static ISQLProvider ObterListaDeRecall(SQLSelectBuilder SQLBuilder, int RecallID)
        {
            SQLBuilder.Tabela = "recall_listas";
            SQLBuilder.AdicionarFiltro("recallid", Comparadores.IGUAL, RecallID);

            return SQLBuilder;
        }

        public static ISQLProvider ObterVeiculosDaLista(SQLSelectBuilder SQLBuilder, int ListaID)
        {
            SQLBuilder.Tabela = "cns_recall_veiculos_com_recallid";
            SQLBuilder.AdicionarFiltro("listaid", Comparadores.IGUAL, ListaID);
            return SQLBuilder;
        }

        public static ISQLProvider ObterProprietariosDosVeiculos(SQLSelectBuilder SQLBuilder, int[] VeiculosIDs)
        {
            SQLBuilder.Tabela = "recall_veiculos_proprietarios";
            SQLBuilder.AdicionarFiltro("veiculoid", Comparadores.LISTADO, VeiculosIDs);
            return SQLBuilder;
        }

        public static ISQLProvider ObterTelefonesDeProprietarios(SQLSelectBuilder SQLBuilder, int[] ProprietariosIDs)
        {
            SQLBuilder.Tabela = "recall_proprietarios_telefones";
            SQLBuilder.AdicionarFiltro("proprietarioid", Comparadores.LISTADO, ProprietariosIDs);
            return SQLBuilder;
        }

        public static ISQLProvider ObterEnderecosDosProprietarios(SQLSelectBuilder SQLBuilder, int[] ProprietariosIDs)
        {
            SQLBuilder.Tabela = "recall_proprietarios_enderecos";
            SQLBuilder.AdicionarFiltro("proprietarioid", Comparadores.LISTADO, ProprietariosIDs);
            return SQLBuilder;

        }

        public static ISQLProvider ObterCidadesAutorizadasDaLista(SQLSelectBuilder SQLBuilder, int ListaID)
        {
            SQLBuilder.Tabela = "recall_listas_cidades_autorizacoes";
            SQLBuilder.AdicionarFiltro("listaid", Comparadores.IGUAL, ListaID);
            return SQLBuilder;
        }

        public static ISQLProvider ObterTransacoesDeConsultas(SQLSelectBuilder SQLBuilder, int ClienteID)
        {
            SQLBuilder.Tabela = "recall_consultas_billing";
            SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
            SQLBuilder.AdicionarFiltro("consolidado", Comparadores.IGUAL, false);
            return SQLBuilder;
        }

        public static ISQLProvider ObterTransacoesDePgtosDeConsultas(SQLSelectBuilder SQLBuilder, int ClienteID)
        {
            SQLBuilder.Tabela = "recall_pagamentos";
            SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
            return SQLBuilder;
        }
    }
}
