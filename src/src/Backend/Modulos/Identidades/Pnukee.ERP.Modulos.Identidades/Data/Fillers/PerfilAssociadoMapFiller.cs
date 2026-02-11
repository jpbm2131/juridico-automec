using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.Modulos.Identidades.Data.Fillers
{
    internal class PerfilAssociadoMapFiller : DataFiller<PerfilAssociadoMap>
    {
        public PerfilAssociadoMapFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public PerfilAssociadoMapFiller(DataPackSource DataPackSource, PerfilAssociadoMap Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<PerfilAssociadoMap>

        protected override void Popular(PerfilAssociadoMap o, DataPack Dados)
        {
            o.RegistroID = Dados.ObterDataInt("perfil_operador_map_id");
            o.RefIDs.PerfilID = Dados.ObterDataInt("perfilid");
            o.RefIDs.OperadorID = Dados.ObterDataInt("operadorid");
        }

        #endregion
    }
}
