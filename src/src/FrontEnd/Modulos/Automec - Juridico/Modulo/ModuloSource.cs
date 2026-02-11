using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.Modulo
{
    public class ModuloSource : IMenuSource, IBundleSource, IPermissaoSource
    {
        #region Implementation of IMenuSource

        public string[] ObterJsonMenu()
        {


            using var Stream = this.GetType().Assembly.GetManifestResourceStream(this.GetType().Namespace + "." + "Menu.json");
            using var reader = new StreamReader(Stream);
            return new[] { reader.ReadToEnd() };

        }

        #endregion
        #region Implementation of IBundleSource

        public string ObterJsonBundle()
        {

            using var Stream = this.GetType().Assembly.GetManifestResourceStream(this.GetType().Namespace + "." + "Bundle.json");
            using var reader = new StreamReader(Stream);
            return reader.ReadToEnd();
        }

        public string ObterResourcesNamespace()
        {
            return this.GetType().Namespace.InverseRemove(0, ".Modulo".Length);
        }



        #endregion


        #region Implementation of IPermissaoSource

        public PermissaoInfo[] ObterListaDePermissoes()
        {

            var Stream = this.GetType().Assembly.GetManifestResourceStream(this.GetType().Namespace + "." + "Permissoes.csv");
            using var reader = new StreamReader(Stream);
            var PermissoesParser = new PermissoesParser(reader.ReadToEnd());
            return PermissoesParser.Parse();

        }



        #endregion
    }
}
