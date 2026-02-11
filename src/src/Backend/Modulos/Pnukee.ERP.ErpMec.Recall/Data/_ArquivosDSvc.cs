using Pnukee.ERP.ErpMec.Juridico.Data.Fillers;
using Pnukee.ERP.ErpMec.Recall.Data.Fillers;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data
{
    internal partial class RecallDSvc
    {
        public EspacoEmDisco ObterEspacoUtilizado(int ClienteID, long EspacoContratado)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterEspacoUtilizado(SQLBuilder: SQLBuilder, ClienteID));
            return new EspacoEmDiscoFiller(DP, new EspacoEmDisco(EspacoContratado)).ObterObjetoPopulado();
        }

        public ArquivoInfo ObterArquivoInfoPeloID(int ArquivoID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterArquivoInfoPeloID(SQLBuilder, ArquivoID));
            return new ArquivoInfoFiller(DP).ObterObjetoPopulado();
        }

        public ArquivoInfo[] ObterArquivosDoRecall(int RecallID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterArquivosDoRecall(SQLBuilder, RecallID));
            return new ArquivoInfoFiller(DP).ObterListaPopulada();

        }

        public void ExpirarArquivo(int ArquivoID)
        {
            BDConector.ExecutarSQL(SQLProvRecall.ExpirarArquivo(ArquivoID));
        }
    }
}
