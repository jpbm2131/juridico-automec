using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class ProbabilidadeFiller : DataFiller<Probabilidade>
    {
        public ProbabilidadeFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public ProbabilidadeFiller(DataPackSource DataPackSource, Probabilidade Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Probabilidade>

        protected override void Popular(Probabilidade o, DataPack Dados)
        {
            o.TagFgColor = Dados.ObterDataString("tagfgcolor");
            o.TagBgColor = Dados.ObterDataString("tagbgcolor");
            o.Nome = Dados.ObterDataString("probabilidade");
            o.RegistroID = Dados.ObterDataInt("probabilidadeid");
            o.ClienteID = Dados.ObterDataInt("_clienteid");

        }

        #endregion
    }
}
