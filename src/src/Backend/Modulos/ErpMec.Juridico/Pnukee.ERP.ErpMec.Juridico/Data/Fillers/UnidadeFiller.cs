using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class UnidadeFiller : DataFiller<Unidade>
    {
        public UnidadeFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public UnidadeFiller(DataPackSource DataPackSource, Unidade Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Unidade>

        protected override void Popular(Unidade o, DataPack Dados)
        {
            o.Nome = Dados.ObterDataString("unidade");
            o.RegistroID = Dados.ObterDataInt("unidadeid");
            o.ClienteID = Dados.ObterDataInt("_clienteid");

        }

        #endregion
    }
}
