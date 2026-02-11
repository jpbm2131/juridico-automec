using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class ObservacaoDeConvocacaoSaverSet : SaverSet<ObservacaoDeConvocacao>
    {
        public ObservacaoDeConvocacaoSaverSet(ObservacaoDeConvocacao OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<ObservacaoDeConvocacao>

        public override SaverPackInfo ObterSaverPackInfo()
        {



            var SP = CriarSaverPackInfo("recall_convocacoes_obs", "observacaoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("convocacaoid", o.RefIDs.ConvocacaoID, BDDataTypes.INT);
            SP.Campos.Adicionar("operadorid", o.RefIDs.OperadorID, BDDataTypes.INT);
            SP.Campos.Adicionar("observacao", o.Observacao, BDDataTypes.STRING);

            if (SP.NovoRegistro)
            {
                SP.Campos.Adicionar("data", o.Data.DateOuNow(), BDDataTypes.DATAHORA);
            }


            return SP;



        }

        #endregion
    }
}
