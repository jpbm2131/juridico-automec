using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class EnderecoFiller : DataFiller<EnderecoDeProprietario>
    {
        public EnderecoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public EnderecoFiller(DataPackSource DataPackSource, EnderecoDeProprietario Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<EnderecoDeProprietario>

        protected override void Popular(EnderecoDeProprietario o, DataPack Dados)
        {

            o.RegistroID = Dados.ObterDataInt("enderecoid");
            o.RefIDs.ProprietarioID = Dados.ObterDataInt("proprietarioid");
            o.Endereco = Dados.ObterDataString("endereco");
            o.Complemento = Dados.ObterDataString("complemento");
            o.Cidade = Dados.ObterDataString("cidade");
            o.Bairro = Dados.ObterDataString("bairro");
            o.CEP = Dados.ObterDataString("cep");
            o.UF = Dados.ObterDataString("uf");
            o.Bairro = Dados.ObterDataString("bairro");
        }

        #endregion
    }
}
