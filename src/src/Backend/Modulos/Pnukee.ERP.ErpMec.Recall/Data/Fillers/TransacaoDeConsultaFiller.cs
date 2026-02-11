using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class TransacaoDeConsultaFiller : DataFiller<Transacao>
    {
        public TransacaoDeConsultaFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }


        private TransacaoDeConsultaFiller(DataPackSource DataPackSource, Transacao Instancia) : base(DataPackSource, Instancia)
        {
        }


        #region Overrides of DataFiller<Transacao>

        protected override void Popular(Transacao o, DataPack Dados)
        {
            o.Valor = Dados.ObterDataDec("valor");
            o.Data = Dados.ObterDataDate("data");
            o.Motivo = Dados.ObterDataString("info");
            o.SourceID = Dados.ObterDataInt("veiculoid");
            o.RegistroID = Dados.ObterDataInt("consultaid");
        }

        #endregion
    }
}
