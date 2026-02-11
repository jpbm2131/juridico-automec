using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class JuridicoConfigsFiller : DataFiller<JuridicoConfigs>
    {
        public JuridicoConfigsFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public JuridicoConfigsFiller(DataPackSource DataPackSource, JuridicoConfigs Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<JuridicoConfigs>

        protected override void Popular(JuridicoConfigs o, DataPack Dados)
        {
            o.ClienteID = Dados.ObterDataInt("_clienteid");
            o.EspacoEmDiscoContratado = Dados.ObterDataLong("espaco_disco");
            o.LicOperadores = Dados.ObterDataInt("lics_operadores");
            o.RegistroID = Dados.ObterDataInt("juridico_configs_id");
            o.ExpiracaoDeArquivoMinutos = Dados.ObterDataInt("expiracao_arquivos_minutos");
        }

        #endregion
    }
}
