using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;
using static Pnukee.ERP.ErpMec.Juridico.DTOs.Processo;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class ProcessoFiller : DataFiller<Processo>
    {
        public ProcessoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public ProcessoFiller(DataPackSource DataPackSource, Processo Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Processo>

        protected override void Popular(Processo o, DataPack Dados)
        {
            o.RegistroID = Dados.ObterDataInt("processoid");
            o.ClienteID = Dados.ObterDataInt("_clienteid");
            o.Numero = Dados.ObterDataString("numero");
            o.Gerente = Dados.ObterDataString("gerente");
            o.Comarca = Dados.ObterDataString("comarca");
            o.Vara = Dados.ObterDataString("vara");
            o.Departamento = Dados.ObterDataString("Departamento");
            o.ValorDaCausa = Dados.ObterDataDec("valorcausa");
            o.Motivos = Dados.ObterDataString("motivos");
            o.FuncaoExercida = Dados.ObterDataString("funcaoexercida");
            o.Andamento = Dados.ObterDataString("andamento");
            o.SetRefIDs(new ProcIDs
            {
                UnidadeID = Dados.ObterDataInt("unidadeid"),
                Unidade2ID = Dados.ObterDataInt("unidade2id"),
                NaturezaID = Dados.ObterDataInt("naturezaid"),
                ProbabilidadeID = Dados.ObterDataInt("probabilidadeid"),
                ResultadoProcessualID = Dados.ObterDataInt("resultadoid"),
                StatusID = Dados.ObterDataInt("statusid"),
                TipoID = Dados.ObterDataInt("tipoid"),
            });


        }

        #endregion
    }
}
