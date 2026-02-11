using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class EspacoEmDiscoFiller : DataFiller<EspacoEmDisco>
    {
        public EspacoEmDiscoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public EspacoEmDiscoFiller(DataPackSource DataPackSource, EspacoEmDisco Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<EspacoEmDisco>

        protected override void Popular(EspacoEmDisco o, DataPack Dados)
        {

            o.Arquivos = Dados.ObterDataInt("arquivos");
            o.EspacoUtilizado = Dados.ObterDataLong("espaco_utilizado");

        }

        #endregion
    }
}
