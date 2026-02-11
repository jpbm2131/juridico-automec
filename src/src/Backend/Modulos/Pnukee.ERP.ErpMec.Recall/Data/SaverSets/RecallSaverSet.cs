using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class RecallSaverSet : SaverSet<DTOs.Recall>
    {
        public RecallSaverSet(DTOs.Recall Recall) : base(Recall)
        {
        }

        #region Overrides of SaverSet<Recall>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("recall_recalls", "recallid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("_clienteid", o.ClienteID, BDDataTypes.INT);
            SP.Campos.Adicionar("codigo", o.Codigo, BDDataTypes.STRING, 30);
            SP.Campos.Adicionar("motivo", o.Motivo, BDDataTypes.STRING, 140);
            SP.Campos.Adicionar("valor", o.Valor, BDDataTypes.DECIMAL);
            SP.Campos.Adicionar("bonus", o.Bonus, BDDataTypes.DECIMAL);
            SP.Campos.Adicionar("observacoes", o.Observacoes, BDDataTypes.STRING, 512);
            SP.Campos.Adicionar("instrucoes_html", o.InstrucoesTecnicasHtml, BDDataTypes.STRING);
            SP.Campos.Adicionar("convocacao_html", o.InstrucoesConvocacaoHtml, BDDataTypes.STRING);
            SP.Campos.Adicionar("datainformativo", o.DataInformativo, BDDataTypes.DATA);
            SP.Campos.Adicionar("ativo", o.Ativo, BDDataTypes.BOOLEAN);

            if (o.RegistroID == 0)
            {
                SP.Campos.Adicionar("datacadastro", o.DataCadastro.isNullDate() ? DateTime.Now : o.DataCadastro, BDDataTypes.DATAHORA);
            }

            return SP;

        }

        #endregion
    }
}
