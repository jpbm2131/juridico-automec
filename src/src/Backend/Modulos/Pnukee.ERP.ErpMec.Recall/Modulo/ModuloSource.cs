using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.Modulo
{
    public class ModuloSource : IModuloERP, IPermissaoSource
    {

        public string ObterResourcesNamespace()
        {
            return this.GetType().Namespace.InverseRemove(0, ".Modulo".Length);
        }


        #region Implementation of IPermissaoSource

        public PermissaoInfo[] ObterListaDePermissoes()
        {

            var Stream = this.GetType().Assembly.GetManifestResourceStream(this.GetType().Namespace + "." + "Permissoes.csv");
            using var reader = new StreamReader(Stream);
            var PermissoesParser = new PermissoesParser(reader.ReadToEnd());
            return PermissoesParser.Parse();

        }

        public PerfilDeOperador ObterPerfilAdmin()
        {

            return new PerfilDeOperador()
            {
                Nome = "Administrador",
                Permissoes = this.ObterListaDePermissoes().Select(x => x.Permissao).ToArray(),
            };

        }

        #endregion
    }
}
