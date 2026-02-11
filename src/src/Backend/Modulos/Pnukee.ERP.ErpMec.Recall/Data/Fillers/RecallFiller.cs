using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    public class RecallFiller : DataFiller<DTOs.Recall>
    {
        public RecallFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public RecallFiller(DataPackSource DataPackSource, DTOs.Recall Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Recall>

        protected override void Popular(DTOs.Recall o, DataPack Dados)
        {
            o.RegistroID = Dados.ObterDataInt("recallid");
            o.ClienteID = Dados.ObterDataInt("_clienteid");
            o.Motivo = Dados.ObterDataString("motivo");
            o.Codigo = Dados.ObterDataString("codigo");
            o.DataCadastro = Dados.ObterDataDate("datacadastro");
            o.Valor = Dados.ObterDataDec("valor");
            o.Bonus = Dados.ObterDataDec("bonus");
            o.Observacoes = Dados.ObterDataString("observacoes");
            o.InstrucoesTecnicasHtml = Dados.ObterDataString("instrucoes_html");
            o.InstrucoesConvocacaoHtml = Dados.ObterDataString("convocacao_html");
            o.Ativo = Dados.ObterDataBol("ativo");
            o.DataInformativo = Dados.ObterDataDate("datainformativo");
        }

        #endregion
    }
}