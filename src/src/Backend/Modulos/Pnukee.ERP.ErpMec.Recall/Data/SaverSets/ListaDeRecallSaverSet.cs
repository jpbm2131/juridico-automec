using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class ListaDeRecallSaverSet : SaverSet<ListaDeRecall>
    {
        public ListaDeRecallSaverSet(ListaDeRecall OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<ListaDeRecall>

        public override SaverPackInfo ObterSaverPackInfo()
        {



            var SP = CriarSaverPackInfo("recall_listas", "listaid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("recallid", o.RefIDs.RecallID, BDDataTypes.INT);
            SP.Campos.Adicionar("arquivoid", o.RefIDs.ArquivoID, BDDataTypes.INT);
            SP.Campos.Adicionar("operadorid", o.RefIDs.OperadorID, BDDataTypes.INT);
            SP.Campos.Adicionar("status", o.Status, BDDataTypes.TINYINT);


            if (o.RegistroID == 0)
            {
                SP.Campos.Adicionar("data", o.DataCadastro.isNullDate() ? DateTime.Now : o.DataCadastro, BDDataTypes.DATAHORA);
            }


            return SP;


        }

        #endregion
    }
}
