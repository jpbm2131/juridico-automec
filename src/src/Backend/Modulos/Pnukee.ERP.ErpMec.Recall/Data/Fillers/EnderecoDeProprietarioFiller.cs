using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class EnderecoDeProprietarioFiller : DataFiller<EnderecoDeProprietario>
    {
        public EnderecoDeProprietarioFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public EnderecoDeProprietarioFiller(DataPackSource DataPackSource, EnderecoDeProprietario Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<EnderecoDeProprietario>

        protected override void Popular(EnderecoDeProprietario o, DataPack Dados)
        {

            o.RegistroID = Dados.ObterDataInt("enderecoid");
            o.Endereco = Dados.ObterDataString("endereco");
            o.Complemento = Dados.ObterDataString("complemento");
            o.Cidade = Dados.ObterDataString("cidade");
            o.Bairro = Dados.ObterDataString("bairro");
            o.CEP = Dados.ObterDataString("cep");
            o.UF = Dados.ObterDataString("uf");

            o.RefIDs.ProprietarioID = Dados.ObterDataInt("proprietarioid");

        }

        #endregion
    }
}
