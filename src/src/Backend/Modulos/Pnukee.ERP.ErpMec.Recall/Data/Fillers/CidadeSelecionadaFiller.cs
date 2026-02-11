using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Cadastal.Locais;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class CidadeSelecionadaFiller : DataFiller<AutorizacaoDeConvocacaoDeCidade>
    {
        public CidadeSelecionadaFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public CidadeSelecionadaFiller(DataPackSource DataPackSource, AutorizacaoDeConvocacaoDeCidade Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<CidadeSelecionadaFiller>

        protected override void Popular(AutorizacaoDeConvocacaoDeCidade o, DataPack Dados)
        {
            o.UF = UFs.ObterUF(Dados.ObterDataString("uf"));
            o.Cidade = Dados.ObterDataString("cidade");
            o.RegistroID = Dados.ObterDataInt("registroid");
            o.Data = Dados.ObterDataDate("data");
            o.RefIDs.ListaID = Dados.ObterDataInt("listaid");
            o.RefIDs.OperadorID = Dados.ObterDataInt("operadorid");
        }

        #endregion
    }
}
