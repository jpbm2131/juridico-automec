using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.Modulos.Identidades.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.Modulos.Identidades.Data.Fillers
{
    internal class OperadorInfoFiller : DataFiller<OperadorInfo>
    {
        public OperadorInfoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }


        #region Overrides of DataFiller<OperadorInfo>

        protected override void Popular(OperadorInfo o, DataPack Dados)
        {
            o.DataCadastro = Dados.ObterDataDate("datacadastro");
            o.UltimoLogon = Dados.ObterDataDate("ultimologon");
            o.Bloqueado = Dados.ObterDataBol("bloqueado");
            o.OperadorID = Dados.ObterDataInt("operadorid");
            o.RegistroID = Dados.ObterDataInt("operadorinfoid");

        }

        #endregion
    }
}
