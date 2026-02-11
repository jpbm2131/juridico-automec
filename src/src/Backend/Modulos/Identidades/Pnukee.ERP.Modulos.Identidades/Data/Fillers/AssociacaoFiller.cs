using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.Modulos.Identidades.Data.Fillers
{
    internal class AssociacaoFiller : DataFiller<Associacao>
    {
        public AssociacaoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }


        #region Overrides of DataFiller<Associacao>

        protected override void Popular(Associacao o, DataPack Dados)
        {
            o.Bloqueado = Dados.ObterDataBol("bloqueado");
            o.RegistroID = Dados.ObterDataInt("registroid");
            o.ClienteID = Dados.ObterDataInt("cliente_erp_id");
            o.OperadorID = Dados.ObterDataInt("operadorid");
            o.ClasseDeAcesso = (ClassesDeAcesso)Dados.ObterDataInt("classedeacesso");
            o.HomePage = Dados.ObterDataString("homepage", "/");

            var Permissoes = Dados.ObterDataString("permissoes", string.Empty);
            var Proibicoes = Dados.ObterDataString("proibicoes", string.Empty);


            if (Permissoes.IsNullOrEmpty())
            {
                o.Permissoes = Array.Empty<string>();
            } else
            {
                o.Permissoes = Permissoes.Split(",").Select(x => x.Trim()).ToArray(); ;
            }

            if (Proibicoes.IsNullOrEmpty())
            {
                o.Proibicoes = Array.Empty<string>();
            } else
            {
                o.Proibicoes = Proibicoes.Split(",").Select(x => x.Trim()).ToArray();
            }

        }

        #endregion


    }
}
