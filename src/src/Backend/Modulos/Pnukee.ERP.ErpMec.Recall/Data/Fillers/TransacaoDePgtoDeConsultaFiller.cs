using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class TransacaoDePgtoDeConsultaFiller : DataFiller<Transacao>
    {
        public TransacaoDePgtoDeConsultaFiller(DataPackSource DataPackSource) : base(DataPackSource, new Transacao(TransacaoMonetariaTipo.CREDITO))
        {
        }


        #region Overrides of DataFiller<Transacao>

        protected override void Popular(Transacao o, DataPack Dados)
        {

            o.Valor = Dados.ObterDataDec("valor");
            o.Data = Dados.ObterDataDate("data");
            o.Motivo = "Pagamento efetuado";
            o.SourceID = Dados.ObterDataInt("pgtoid");
            o.RegistroID = Dados.ObterDataInt("pgtoid");
        }

        #endregion
    }
}
