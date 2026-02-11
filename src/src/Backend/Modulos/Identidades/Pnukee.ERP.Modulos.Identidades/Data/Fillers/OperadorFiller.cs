using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.Modulos.Identidades.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.Modulos.Identidades.Data.Fillers
{
    internal class OperadorFiller : DataFiller<Operador>
    {
        public OperadorFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        #region Overrides of DataFiller<Operador>

        protected override void Popular(Operador o, DataPack Dados)
        {

            o.Nome = Dados.ObterDataString("nome");
            o.RegistroID = Dados.ObterDataInt("operadorid");
            o.RequerTrocaDeSenha = Dados.ObterDataBol("reset_senha");
        }

        #endregion
    }
}
