using Pnukee.ERP.Interfaces.BackEnd.Auth;

namespace Pnukee.ERP.Modulos.Identidades.DTOs
{
    internal class Credenciais : ICredenciais
    {
        public Credenciais(string Username, string Senha)
        {
            this.Username = Username;
            this.Senha = Senha;
        }

        public string Username { get; set; }
        public string Senha { get; set; }


    }
}
