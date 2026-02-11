using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class ConvocacaoSaverSet : SaverSet<Convocacao>
    {


        public ConvocacaoSaverSet(Convocacao OrigemDeDados) : base(OrigemDeDados)
        {
            if (OrigemDeDados.RefIDs.VeiculoID <= 0) throw new InvalidOperationException("O veículoid não foi definido nas referencias da convocação.");
            if (OrigemDeDados.RefIDs.OperadorID <= 0) throw new InvalidOperationException("O operadorid não foi definido nas referencias da convocação.");
        }

        #region Overrides of SaverSet<Convocacao>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("recall_convocacoes", "convocacaoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("veiculoid", o.RefIDs.VeiculoID, BDDataTypes.INT);
            SP.Campos.Adicionar("operadorid", o.RefIDs.OperadorID, BDDataTypes.INT);

            if (!o.DataFim.isNullDate())
            {
                SP.Campos.Adicionar("datafim", o.DataFim, BDDataTypes.DATAHORA);
            } else
            {
                SP.Campos.Adicionar("datafim", null, BDDataTypes.DATAHORA);
            }

            if (SP.NovoRegistro)
            {
                SP.Campos.Adicionar("status", 0, BDDataTypes.SMALLINT);
                SP.Campos.Adicionar("datainicio", o.DataInicio.DateOuNow(), BDDataTypes.DATAHORA);
            }

            return SP;


        }

        #endregion
    }
}
