using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class RegistroDeLogSaverSet : SaverSet<RegistroDeLog>
    {
        public RegistroDeLogSaverSet(RegistroDeLog OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<RegistroDeLog>

        public override SaverPackInfo ObterSaverPackInfo()
        {

            var SP = CriarSaverPackInfo("recall_objetos_logs", "logid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("source_tipo", o.SourceTipo, BDDataTypes.TINYINT);
            SP.Campos.Adicionar("source_id", o.SourceID, BDDataTypes.INT);
            SP.Campos.Adicionar("log", o.Log, BDDataTypes.STRING, 255);
            SP.Campos.Adicionar("operadorid", (o.OperadorID > 0) ? o.OperadorID : null, BDDataTypes.INT);
            SP.Campos.Adicionar("status", o.Status, BDDataTypes.INT);
            SP.Campos.Adicionar("observacoes", o.Observacoes, BDDataTypes.STRING, 512);
            if (SP.NovoRegistro)
            {
                SP.Campos.Adicionar("data", o.Data.isNullDate() ? DateTime.Now : o.Data, BDDataTypes.DATAHORA);
            }

            return SP;

        }

        #endregion
    }
}
