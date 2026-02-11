using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Juridico.Data.SaverSets
{
    internal class ParteSaverSet : SaverSet<ParteDeProcesso>
    {
        public ParteSaverSet(ParteDeProcesso OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<ParteDeProcesso>

        public override SaverPackInfo ObterSaverPackInfo()
        {

            var SP = CriarSaverPackInfo("juridico_processos_partes", "parteid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("processoid", o.ProcessoID, BDDataTypes.SMALLINT);
            SP.Campos.Adicionar("nome", o.Nome.PCase(), BDDataTypes.STRING, 50);
            SP.Campos.Adicionar("ehpoloativo", !o.PoloPassivo, BDDataTypes.BOOLEAN);

            return SP;


        }

        #endregion
    }
}
