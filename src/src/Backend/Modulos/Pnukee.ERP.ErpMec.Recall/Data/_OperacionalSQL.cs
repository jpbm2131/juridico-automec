using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;

namespace Pnukee.ERP.ErpMec.Recall.Data
{
    internal static partial class SQLProvRecall
    {
        public static ISQLProvider ObterRecallsParaOperacao(SQLSelectBuilder SQLBuilder, int ClienteID)
        {
            SQLBuilder.Tabela = "cns_recall_recalls_operacao";
            SQLBuilder.AdicionarFiltro("_clienteid", Comparadores.IGUAL, ClienteID);
            SQLBuilder.AdicionarClassificacao("datacadastro", TiposDeClassificacoes.ASCENDENTE);

            return SQLBuilder;
        }

        public static ISQLProvider ObterIDsDeVeiculosParaOperacao(SQLSelectBuilder SQLBuilder, int RecallID)
        {
            SQLBuilder.Tabela = "cns_recall_veiculos_com_recallid";
            SQLBuilder.Colunas = "veiculoid";
            SQLBuilder.AdicionarFiltro("recallid", Comparadores.IGUAL, RecallID);
            SQLBuilder.AdicionarFiltro("status", Comparadores.MAIOR_QUE, (int)StatusDeVeiculo.LISTADO);

            return SQLBuilder;
        }


        public static ISQLProvider ObterConvocacaoDoVeiculo(SQLSelectBuilder SQLBuilder, int VeiculoID)
        {
            SQLBuilder.Tabela = "recall_convocacoes";
            SQLBuilder.AdicionarFiltro("veiculoid", Comparadores.IGUAL, VeiculoID);

            return SQLBuilder;
        }

        public static string SetarVeiculoPesquisado(int VeiculoID)
        {
            return $"UPDATE recall_veiculos set proprietario_atualizado=true WHERE veiculoid={VeiculoID}";
        }


        public static ISQLProvider ObterConvocacoesDosVeiculos(SQLSelectBuilder SQLBuilder, int[] VeiculosIDs)
        {
            if (VeiculosIDs.SafeCount() == 0)
            {
                VeiculosIDs = new[] { 0 };
            }

            SQLBuilder.Tabela = "recall_convocacoes";
            SQLBuilder.AdicionarFiltro("veiculoid", Comparadores.LISTADO, VeiculosIDs);

            return SQLBuilder;
        }
    }
}
