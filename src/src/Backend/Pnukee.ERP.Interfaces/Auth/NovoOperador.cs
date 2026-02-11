using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Interfaces.Modulos;

namespace Pnukee.ERP.Interfaces.BackEnd.Auth
{
    public class NovoOperador : Objeto
    {
        public int ClienteID { get; }

        public NovoOperador(int ClienteID)
        {
            if (ClienteID <= 0) throw new ArgumentOutOfRangeException(nameof(ClienteID));
            this.ClienteID = ClienteID;
        }
        public string Nome { get; set; }
        public string Email { get; set; }
        public bool Bloqueado { get; set; }
        public string[] Permissoes { get; set; }
        public string[] Proibicoes { get; set; }

        public PerfilDeOperador Perfil { get; set; }
        public string HomePage { get; set; }

        #region Overrides of Objeto

        protected override string GetToString()
        {
            return this.Nome;
        }

        #endregion
    }
}
