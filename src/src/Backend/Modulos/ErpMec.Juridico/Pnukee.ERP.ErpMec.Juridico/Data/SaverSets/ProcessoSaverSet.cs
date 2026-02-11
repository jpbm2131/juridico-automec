using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Juridico.Data.SaverSets
{
    internal class ProcessoSaverSet : SaverSet<Processo>
    {
        public ProcessoSaverSet(Processo OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<Processo>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("juridico_processos", "processoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("_clienteid", o.ClienteID, BDDataTypes.INT);
            SP.Campos.Adicionar("numero", o.Numero.Replace(" ", ""), BDDataTypes.STRING, 30);
            SP.Campos.Adicionar("naturezaid", NullParaZero(o.RefIDs.NaturezaID), BDDataTypes.SMALLINT);
            SP.Campos.Adicionar("gerente", o.Gerente.PCase(), BDDataTypes.STRING, 40);
            SP.Campos.Adicionar("comarca", o.Comarca.PCase(), BDDataTypes.STRING, 30);
            SP.Campos.Adicionar("vara", o.Vara.PCase(), BDDataTypes.STRING, 30);
            SP.Campos.Adicionar("unidadeid", NullParaZero(o.RefIDs.UnidadeID), BDDataTypes.SMALLINT);
            SP.Campos.Adicionar("departamento", o.Departamento, BDDataTypes.STRING, 30);
            SP.Campos.Adicionar("valorcausa", NullParaZeroDec(o.ValorDaCausa), BDDataTypes.DECIMAL);
            SP.Campos.Adicionar("motivos", o.Motivos, BDDataTypes.STRING);
            SP.Campos.Adicionar("funcaoexercida", o.Motivos, BDDataTypes.STRING);
            SP.Campos.Adicionar("probabilidadeid", NullParaZero(o.RefIDs.ProbabilidadeID), BDDataTypes.SMALLINT);
            SP.Campos.Adicionar("resultadoid", NullParaZero(o.RefIDs.ResultadoProcessualID), BDDataTypes.SMALLINT);
            SP.Campos.Adicionar("funcaoexercida", o.FuncaoExercida, BDDataTypes.STRING, 30);
            SP.Campos.Adicionar("unidade2id", NullParaZero(o.RefIDs.Unidade2ID), BDDataTypes.SMALLINT);
            SP.Campos.Adicionar("statusid", NullParaZero(o.RefIDs.StatusID), BDDataTypes.SMALLINT);
            SP.Campos.Adicionar("tipoid", NullParaZero(o.RefIDs.TipoID), BDDataTypes.SMALLINT);
            SP.Campos.Adicionar("andamento", o.Andamento, BDDataTypes.STRING);

            return SP;


        }

        private object NullParaZero(int IntValue)
        {
            return (IntValue <= 0) ? null : IntValue;
        }
        private object NullParaZeroDec(decimal IntValue)
        {
            return (IntValue <= 0) ? null : IntValue;
        }

        #endregion
    }
}
