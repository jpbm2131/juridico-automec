using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;

namespace Pnukee.ERP.ErpMec.Recall.Data
{
    internal static partial class SQLProvRecall
    {
        public static ISQLProvider ObterEspacoUtilizado(SQLSelectBuilder SQLBuilder, int ClienteID)
        {
            return new SQLRaw($"Select COALESCE(sum(tamanho),0) as espaco_utilizado, count(*) arquivos from recall_arquivos where _clienteid={ClienteID} AND status={(int)ArquivoStoredStatus.ARMAZENADO_CONFIRMADO}");
        }

        public static ISQLProvider ObterArquivosDoRecall(SQLSelectBuilder SQLBuilder, int RecallID)
        {
            SQLBuilder.Tabela = "cns_recall_recall_arquivos";
            SQLBuilder.AdicionarFiltro("recallid", Comparadores.IGUAL, RecallID);

            return SQLBuilder;
        }

        public static string ExpirarArquivo(int ArquivoID)
        {
            return $"UPDATE recall_arquivos set expiracao='{DateTime.Now.AddDays(-1).ToISO()}', status={(int)ArquivoStoredStatus.ARMAZENADO_TEMPORARIO} WHERE arquivoid={ArquivoID}";
        }
    }
}
