using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Cadastal.Docs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class ProprietarioFiller : DataFiller<Proprietario>
    {

        public ProprietarioFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public ProprietarioFiller(DataPackSource DataPackSource, Proprietario Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Proprietario>

        protected override void Popular(Proprietario o, DataPack Dados)
        {

            o.RegistroID = Dados.ObterDataInt("proprietarioid");
            o.RefIDs.VeiculoID = Dados.ObterDataInt("veiculoid");
            o.Nome = Dados.ObterDataString("nome");
            o.UDoc = UDoc.TryParse(Dados.ObterDataString("udoc", string.Empty));
            o.Status = (StatusDeProprietario)Dados.ObterDataInt("status");
            o.DataCadastro = Dados.ObterDataDate("datacadastro");

        }
    }


    #endregion
}
