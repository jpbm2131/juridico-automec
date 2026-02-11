using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class ProcessoDeListagemFiller : DataFiller<ProcessoDeListagem>
    {
        public ProcessoDeListagemFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public ProcessoDeListagemFiller(DataPackSource DataPackSource, ProcessoDeListagem Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Processo>

        protected override void Popular(ProcessoDeListagem o, DataPack Dados)
        {
            o.RegistroID = Dados.ObterDataInt("processoid");
            o.ClienteID = Dados.ObterDataInt("_clienteid");
            o.Numero = Dados.ObterDataString("numero");
            o.Comarca = Dados.ObterDataString("comarca");
            o.ValorDaCausa = Dados.ObterDataDec("valorcausa");
            o.SetRefIDs(new ProcessoDeListagem.ProcIDs
            {
                UnidadeID = Dados.ObterDataInt("unidadeid"),
                NaturezaID = Dados.ObterDataInt("naturezaid"),
                ProbabilidadeID = Dados.ObterDataInt("probabilidadeid"),
                ResultadoProcessualID = Dados.ObterDataInt("resultadoid"),
            });
        }

        #endregion
    }
}
