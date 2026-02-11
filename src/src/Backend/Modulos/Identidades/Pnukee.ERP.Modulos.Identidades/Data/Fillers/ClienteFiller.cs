using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.Modulos.Identidades.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.Modulos.Identidades.Data.Fillers
{
    internal class ClienteFiller : DataFiller<Cliente>
    {
        public ClienteFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        #region Overrides of DataFiller<Cliente>

        protected override void Popular(Cliente o, DataPack Dados)
        {
            o.Nome = Dados.ObterDataString("nome");
            o.RegistroID = Dados.ObterDataInt("cliente_erp_id");
        }

        #endregion
    }
}
