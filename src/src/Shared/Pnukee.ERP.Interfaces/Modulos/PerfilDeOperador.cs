using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Interfaces.Modulos
{
    public class PerfilDeOperador : ObjetoNomeIndex, IObjetoDeCliente
    {
        public PerfilDeOperador()
        {

        }

        public PerfilDeOperador(bool Admin)
        {
            this.PerfilAdmin = Admin;
        }
        public bool PerfilAdmin { get; set; }
        public string[] Permissoes { get; set; }
        public string[] Proibicoes { get; set; }

        #region Implementation of IObjetoDeCliente

        public int ClienteID { get; set; }
        public string Modulo { get; set; }

        #endregion
    }
}
