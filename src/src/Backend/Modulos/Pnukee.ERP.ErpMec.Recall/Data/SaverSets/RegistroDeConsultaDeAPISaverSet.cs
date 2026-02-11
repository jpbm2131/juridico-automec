using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class RegistroDeConsultaDeAPISaverSet : SaverSet<RegistroDeConsultaDeAPI>
    {
        public RegistroDeConsultaDeAPISaverSet(RegistroDeConsultaDeAPI OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<RegistroDeConsultaDeAPI>

        public override SaverPackInfo ObterSaverPackInfo()
        {

            var SP = CriarSaverPackInfo("recall_consultas_api", "consulta_id");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("key", o.Key, BDDataTypes.STRING, 30);
            SP.Campos.Adicionar("key_tipo", o.KeyTipo, BDDataTypes.INT);
            SP.Campos.Adicionar("data", o.Data, BDDataTypes.DATAHORA);
            SP.Campos.Adicionar("dados", o.Dados, BDDataTypes.STRING);

            return SP;
        }

        #endregion
    }
}
