using Pnukee.ERP.Interfaces.Modulos;

namespace Pnukee.ERP.Web.Modulos.Clientes.Modulo
{
    public class ModuloSource : IMenuSource
    {
        #region Implementation of IMenuSource

        public string[] ObterJsonMenu()
        {

            using var Stream = this.GetType().Assembly.GetManifestResourceStream(this.GetType().Namespace + "." + "Menu.json");
            using var reader = new StreamReader(Stream);
            return new[] { reader.ReadToEnd() };

        }

        #endregion


    }
}
