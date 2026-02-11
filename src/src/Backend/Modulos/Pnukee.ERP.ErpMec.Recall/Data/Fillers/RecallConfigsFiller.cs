using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class RecallConfigsFiller : DataFiller<RecallConfigs>
    {
        public RecallConfigsFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public RecallConfigsFiller(DataPackSource DataPackSource, RecallConfigs Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<RecallConfigs>

        protected override void Popular(RecallConfigs o, DataPack Dados)
        {
            o.ClienteID = Dados.ObterDataInt("_clienteid");
            o.EspacoEmDiscoContratado = Dados.ObterDataLong("espaco_disco");
            o.LicOperadores = Dados.ObterDataInt("lics_operadores");
            o.RegistroID = Dados.ObterDataInt("recall_configs_id");
            o.ExpiracaoDeArquivoMinutos = Dados.ObterDataInt("expiracao_arquivos_minutos");
            o.ValorDaConsulta = Dados.ObterDataDec("valor_consulta");
        }

        #endregion
    }
}
