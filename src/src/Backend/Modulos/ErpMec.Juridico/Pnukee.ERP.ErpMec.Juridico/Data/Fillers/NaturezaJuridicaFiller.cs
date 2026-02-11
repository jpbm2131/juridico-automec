using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class NaturezaJuridicaFiller : DataFiller<NaturezaJuridica>
    {
        public NaturezaJuridicaFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public NaturezaJuridicaFiller(DataPackSource DataPackSource, NaturezaJuridica Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<NaturezaJuridica>

        protected override void Popular(NaturezaJuridica o, DataPack Dados)
        {
            o.TagFgColor = Dados.ObterDataString("tagfgcolor");
            o.TagBgColor = Dados.ObterDataString("tagbgcolor");
            o.Nome = Dados.ObterDataString("natureza");
            o.RegistroID = Dados.ObterDataInt("naturezajuridicaid");
            o.ClienteID = Dados.ObterDataInt("_clienteid");

        }

        #endregion
    }
}
