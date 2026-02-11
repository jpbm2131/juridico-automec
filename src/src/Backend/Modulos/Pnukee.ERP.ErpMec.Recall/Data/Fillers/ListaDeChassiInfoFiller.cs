using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class ListaDeRecallFiller : DataFiller<ListaDeRecall>
    {
        public ListaDeRecallFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public ListaDeRecallFiller(DataPackSource DataPackSource, ListaDeRecall Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<ListaDeChassis>

        protected override void Popular(ListaDeRecall o, DataPack Dados)
        {
            o.RegistroID = Dados.ObterDataInt("listaid");

            o.RefIDs.RecallID = Dados.ObterDataInt("recallid");
            o.RefIDs.ArquivoID = Dados.ObterDataInt("arquivoid");
            o.RefIDs.OperadorID = Dados.ObterDataInt("operadorid");
            o.DataCadastro = Dados.ObterDataDate("data");
            o.Status = (StatusDeListaDeRecall)Dados.ObterDataInt("status");
        }

        #endregion
    }
}
