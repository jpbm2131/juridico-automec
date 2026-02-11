using Pnukee.ERP.Modulos.Identidades.DTOs;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.Modulos.Identidades.Data.SaverSets
{
    internal class OperadorInfoSaverSet : SaverSet<OperadorInfo>
    {
        public OperadorInfoSaverSet(OperadorInfo OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<OperadorInfo>

        public override SaverPackInfo ObterSaverPackInfo()
        {

            var SP = CriarSaverPackInfo("operadores_info", "operadorinfoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("operadorid", o.OperadorID, BDDataTypes.INT);
            SP.Campos.Adicionar("bloqueado", o.Bloqueado, BDDataTypes.BOOLEAN);

            if (SP.NovoRegistro)
            {
                if (o.DataCadastro.isNullDate()) o.DataCadastro = DateTime.Now;
                SP.Campos.Adicionar("datacadastro", o.DataCadastro, BDDataTypes.DATAHORA);
            }

            return SP;

        }

        #endregion
    }
}
