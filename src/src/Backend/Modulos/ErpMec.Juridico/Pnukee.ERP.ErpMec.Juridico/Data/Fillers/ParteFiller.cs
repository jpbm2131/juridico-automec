using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class ParteFiller : DataFiller<ParteDeProcesso>
    {
        public ParteFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public ParteFiller(DataPackSource DataPackSource, ParteDeProcesso Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<ParteDeProcesso>

        protected override void Popular(ParteDeProcesso o, DataPack Dados)
        {
            o.RegistroID = Dados.ObterDataInt("parteid");
            o.ProcessoID = Dados.ObterDataInt("processoid");
            o.Nome = Dados.ObterDataString("nome");
            o.PoloPassivo = Dados.ObterDataBol("ehpoloativo");
        }

        #endregion
    }
}
