using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.Modulos.Identidades.Data.SaverSets
{
    internal class PerfilDeOperadorSaverSet : SaverSet<PerfilDeOperador>
    {
        public PerfilDeOperadorSaverSet(PerfilDeOperador OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<PerfilDeOperador>

        public override SaverPackInfo ObterSaverPackInfo()
        {

            var SP = CriarSaverPackInfo("perfis_operadores", "perfilid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("_clienteid", o.ClienteID, BDDataTypes.INT);
            SP.Campos.Adicionar("nome", o.Nome, BDDataTypes.STRING, 20);

            if (o.Permissoes.SafeCount() > 0)
            {
                SP.Campos.Adicionar("permissoes", string.Join(',', o.Permissoes.Where(x => !x.IsNullOrEmpty()).ToArray()), BDDataTypes.STRING);
            } else
            {
                SP.Campos.Adicionar("permissoes", null, BDDataTypes.STRING);
            }

            if (o.Proibicoes.SafeCount() > 0)
            {
                SP.Campos.Adicionar("proibicoes", string.Join(',', o.Proibicoes.Where(x => !x.IsNullOrEmpty()).ToArray()), BDDataTypes.STRING);
            } else
            {
                SP.Campos.Adicionar("proibicoes", null, BDDataTypes.STRING);
            }

            if (!o.Modulo.IsNullOrEmpty())
            {
                SP.Campos.Adicionar("modulo", o.Modulo, BDDataTypes.STRING, 30);
            } else
            {
                SP.Campos.Adicionar("modulo", o.Modulo, BDDataTypes.STRING, 30);
            }


            return SP;



        }

        #endregion
    }
}
