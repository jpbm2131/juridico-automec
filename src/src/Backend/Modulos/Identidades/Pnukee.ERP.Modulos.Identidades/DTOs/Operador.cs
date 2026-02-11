using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Modulos.Identidades.DTOs
{
    public class Operador : ObjetoNomeIndex, IOperador
    {
        public bool RequerTrocaDeSenha { get; set; }
        public override string ToString()
        {
            var Nm = this.Nome ?? $"{{{this.GetType().Name}}} ";
            return $"[{this.RegistroID}] - " + Nm;
        }
    }
}
