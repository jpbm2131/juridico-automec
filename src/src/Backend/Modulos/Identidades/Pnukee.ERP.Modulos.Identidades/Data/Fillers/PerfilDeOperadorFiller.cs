using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.Modulos.Identidades.Data.Fillers
{
    internal class PerfilDeOperadorFiller : DataFiller<PerfilDeOperador>
    {
        public PerfilDeOperadorFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public PerfilDeOperadorFiller(DataPackSource DataPackSource, PerfilDeOperador Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<PerfilDeOperador>

        protected override void Popular(PerfilDeOperador o, DataPack Dados)
        {
            o.Permissoes = Dados.ObterDataString("permissoes", string.Empty).Split(",");
            o.Proibicoes = Dados.ObterDataString("proibicoes", string.Empty).Split(",");
            o.RegistroID = Dados.ObterDataInt("perfilid");
            o.ClienteID = Dados.ObterDataInt("_clienteid");
            o.Nome = Dados.ObterDataString("nome");
            o.Modulo = Dados.ObterDataString("modulo");
        }

        #endregion
    }
}
