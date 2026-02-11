using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class ResultadoProcessualFiller : DataFiller<ResultadoProcessual>
    {
        public ResultadoProcessualFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public ResultadoProcessualFiller(DataPackSource DataPackSource, ResultadoProcessual Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Probabilidade>

        protected override void Popular(ResultadoProcessual o, DataPack Dados)
        {
            o.TagFgColor = Dados.ObterDataString("tagfgcolor");
            o.TagBgColor = Dados.ObterDataString("tagbgcolor");
            o.Nome = Dados.ObterDataString("resultado");
            o.RegistroID = Dados.ObterDataInt("resultadoid");
            o.ClienteID = Dados.ObterDataInt("_clienteid");

        }

        #endregion
    }
}
