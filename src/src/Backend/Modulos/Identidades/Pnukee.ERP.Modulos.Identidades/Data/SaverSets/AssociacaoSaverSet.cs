using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.Modulos.Identidades.Data.SaverSets
{
    internal class AssociacaoSaverSet : SaverSet<Associacao>
    {
        public AssociacaoSaverSet(Associacao OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<Associacao>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("operadores_x_clientes_map", "registroid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("cliente_erp_id", o.ClienteID, BDDataTypes.INT);
            SP.Campos.Adicionar("operadorid", o.OperadorID, BDDataTypes.INT);
            SP.Campos.Adicionar("bloqueado", o.Bloqueado, BDDataTypes.BOOLEAN);
            SP.Campos.Adicionar("classedeacesso", o.ClasseDeAcesso, BDDataTypes.INT);
            SP.Campos.Adicionar("permissoes", string.Join(',', o.Permissoes.Select(x => x.ToLowerInvariant())), BDDataTypes.STRING);
            SP.Campos.Adicionar("proibicoes", string.Join(',', o.Proibicoes.Select(x => x.ToLowerInvariant())), BDDataTypes.STRING);
            SP.Campos.Adicionar("homepage", o.HomePage, BDDataTypes.STRING);
            return SP;


        }

        #endregion
    }
}
