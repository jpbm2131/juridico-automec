using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;

namespace Pnukee.ERP.ErpMec.Recall.Data
{
    internal static partial class SQLProvRecall
    {
        public static ISQLProvider ObterLogs(SQLSelectBuilder SQLBuilder, LogSources Source, int[] SourceIDs)
        {



            SQLBuilder.Tabela = "recall_objetos_logs";
            SQLBuilder.AdicionarFiltro("source_tipo", Comparadores.IGUAL, (int)Source);

            if (SourceIDs.SafeCount() > 0)
            {
                SQLBuilder.AdicionarFiltro("source_id", Comparadores.LISTADO, SourceIDs);
            } else
            {
                SQLBuilder.AdicionarFiltro("source_id", Comparadores.IGUAL, 0);
            }



            return SQLBuilder;
        }
        public static ISQLProvider ObterVeiculosPelosIDs(SQLSelectBuilder SQLBuilder, int[] VeiculoIDs)
        {
            SQLBuilder.Tabela = "cns_recall_veiculos_com_recallid";
            SQLBuilder.AdicionarFiltro("veiculoid", Comparadores.LISTADO, VeiculoIDs);

            return SQLBuilder;
        }

        public static ISQLProvider ObterVeiculosPelosID(SQLSelectBuilder SQLBuilder, int VeiculoID)
        {
            SQLBuilder.Tabela = "cns_recall_veiculos_com_recallid";
            SQLBuilder.AdicionarFiltro("veiculoid", Comparadores.IGUAL, VeiculoID);

            return SQLBuilder;
        }

        public static ISQLProvider ObterVeiculoIDDaConvocacao(SQLSelectBuilder SQLBuilder, int ConvocacaoID)
        {
            SQLBuilder.Tabela = "recall_convocacoes";
            SQLBuilder.Colunas = "veiculoid";
            SQLBuilder.AdicionarFiltro("convocacaoid", Comparadores.IGUAL, ConvocacaoID);

            return SQLBuilder;
        }

        public static ISQLProvider ObterAgendamentos(SQLSelectBuilder SQLBuilder, int ConvocacaoID)
        {

            SQLBuilder.Tabela = "recall_agendamentos";
            SQLBuilder.AdicionarFiltro("convocacaoid", Comparadores.IGUAL, ConvocacaoID);

            return SQLBuilder;

        }

        public static ISQLProvider ObterAgendamento(SQLSelectBuilder SQLBuilder, int AgendamentoID)
        {
            SQLBuilder.Tabela = "recall_agendamentos";
            SQLBuilder.AdicionarFiltro("agendamentoid", Comparadores.IGUAL, AgendamentoID);

            return SQLBuilder;
        }

        public static ISQLProvider ObterConvocacaoObs(SQLSelectBuilder SQLBuilder, int ConvocacaoID)
        {
            SQLBuilder.Tabela = "recall_convocacoes_obs";
            SQLBuilder.AdicionarFiltro("convocacaoid", Comparadores.IGUAL, ConvocacaoID);
            SQLBuilder.AdicionarClassificacao("data", TiposDeClassificacoes.ASCENDENTE);

            return SQLBuilder;
        }

        public static ISQLProvider ObterAgendamentosDoRecall(SQLSelectBuilder SQLBuilder, int RecallID)
        {
            SQLBuilder.Tabela = "cns_recall_agendamentos_com_recall";
            SQLBuilder.AdicionarFiltro("recallid", Comparadores.IGUAL, RecallID);
            SQLBuilder.AdicionarClassificacao("data", TiposDeClassificacoes.ASCENDENTE);

            return SQLBuilder;

        }
    }
}
