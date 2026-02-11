using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Juridico.Data.SaverSets
{
    internal class AudienciaSaverSet : SaverSet<Audiencia>
    {
        public AudienciaSaverSet(Audiencia Audiencia) : base(Audiencia)
        {
        }

        #region Overrides of SaverSet<Audiencia>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("juridico_processos_audiencias", "audienciaid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("processoid", o.ProcessoID, BDDataTypes.SMALLINT);
            SP.Campos.Adicionar("data", CriarTimestamp(o), BDDataTypes.DATAHORA);

            return SP;


        }

        private DateTime CriarTimestamp(Audiencia Audiencia)
        {

            var Campos = Audiencia.Hora.Split(":");

            return Audiencia.Data.SomenteData().AddHours(Convert.ToInt32(Campos[0])).AddMinutes(Convert.ToInt32(Campos[1]));

        }

        #endregion
    }
}
