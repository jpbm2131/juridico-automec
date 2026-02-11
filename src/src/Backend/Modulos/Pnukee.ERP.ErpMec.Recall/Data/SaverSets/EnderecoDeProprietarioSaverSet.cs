using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class EnderecoDeProprietarioSaverSet : SaverSet<EnderecoDeProprietario>
    {
        public EnderecoDeProprietarioSaverSet(EnderecoDeProprietario EnderecoDeProprietario) : base(EnderecoDeProprietario)
        {
        }

        #region Overrides of SaverSet<EnderecoDeProprietario>

        public override SaverPackInfo ObterSaverPackInfo()
        {

            var SP = CriarSaverPackInfo("recall_proprietarios_enderecos", "enderecoid");

            var o = this.OrigemDeDados;
            SP.Campos.Adicionar("proprietarioid", o.RefIDs.ProprietarioID, BDDataTypes.INT);
            SP.Campos.Adicionar("endereco", NullOu(o.Endereco, Transform.PCASE), BDDataTypes.STRING, 255);
            SP.Campos.Adicionar("complemento", o.Complemento, BDDataTypes.STRING, 15);
            SP.Campos.Adicionar("cidade", NullOu(o.Cidade, Transform.PCASE), BDDataTypes.STRING, 35);
            SP.Campos.Adicionar("bairro", NullOu(o.Bairro, Transform.PCASE), BDDataTypes.STRING, 75);
            SP.Campos.Adicionar("cep", o.CEP, BDDataTypes.STRING, 9);
            SP.Campos.Adicionar("uf", NullOu(o.UF, Transform.UCASE), BDDataTypes.STRING, 2);

            return SP;

        }

        private enum Transform
        {
            NONE,
            UCASE,
            LCASE,
            PCASE
        }
        private string NullOu(string RefString, Transform Transforme)
        {
            if (RefString.IsNullOrEmpty()) return null;

            return Transforme switch
            {
                Transform.NONE => RefString,
                Transform.UCASE => RefString.ToUpperInvariant(),
                Transform.LCASE => RefString.ToLowerInvariant(),
                Transform.PCASE => RefString.PCase(),
                _ => RefString
            };
        }

        #endregion


    }

}
