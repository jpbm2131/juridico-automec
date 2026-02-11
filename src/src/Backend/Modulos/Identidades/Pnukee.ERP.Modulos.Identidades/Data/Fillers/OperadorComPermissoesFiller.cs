using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.Modulos.Identidades.Data.Fillers
{
    internal class OperadorComPermissoesFiller : DataFiller<OperadorComPermissoes>
    {
        public OperadorComPermissoesFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public OperadorComPermissoesFiller(DataPackSource DataPackSource, OperadorComPermissoes Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<OperadorComPermissoes>

        protected override void Popular(OperadorComPermissoes o, DataPack Dados)
        {
            o.RegistroID = Dados.ObterDataInt("operadorid");
            o.Nome = Dados.ObterDataString("nome");
            o.ClasseDeAcesso = (ClassesDeAcesso)Dados.ObterDataInt("classedeacesso");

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
                o.Proibicoes = Permissoes.Split(",").Select(x => x.Trim()).ToArray();
            }
        }

        #endregion
    }
}
