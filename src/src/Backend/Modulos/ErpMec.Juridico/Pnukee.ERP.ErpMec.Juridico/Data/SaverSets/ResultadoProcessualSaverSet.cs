using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Juridico.Data.SaverSets
{
    internal class ResultadoProcessualSaverSet : SaverSet<ResultadoProcessual>
    {
        public ResultadoProcessualSaverSet(ResultadoProcessual ResultadoProcessual) : base(ResultadoProcessual)
        {
        }

        #region Overrides of SaverSet<Unidade>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("juridico_resultados", "resultadoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("_clienteid", o.ClienteID, BDDataTypes.SMALLINT);
            SP.Campos.Adicionar("resultado", o.Nome, BDDataTypes.STRING, 30);
            SP.Campos.Adicionar("tagbgcolor", o.TagBgColor.PCase(), BDDataTypes.STRING, 7);
            SP.Campos.Adicionar("tagfgcolor", o.TagFgColor.PCase(), BDDataTypes.STRING, 7);


            return SP;


        }

        #endregion
    }
}
