using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class ConvocacaoFiller : DataFiller<Convocacao>
    {
        public ConvocacaoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public ConvocacaoFiller(DataPackSource DataPackSource, Convocacao Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Convocacao>

        protected override void Popular(Convocacao o, DataPack Dados)
        {
            o.RegistroID = Dados.ObterDataInt("convocacaoid");
            o.Status = (StatusDeConvocacao)Dados.ObterDataInt("status");


            o.DataInicio = Dados.ObterDataDate("datainicio");
            o.DataFim = Dados.ObterDataDate("datafim");


            o.RefIDs.VeiculoID = Dados.ObterDataInt("veiculoid");
            o.RefIDs.OperadorID = Dados.ObterDataInt("operadorid");

        }

        #endregion
    }
}
