using System.ComponentModel.DataAnnotations;
using Mapster;
using Pnukee.ERP.Interfaces.Atributos;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Request
{
    public class NovoOperador
    {
        [Requerido()]
        public string Nome { get; set; }
        [EmailAddress(ErrorMessage = "O e-mail não é válido")]
        public string Email { get; set; }
        public bool Bloqueado { get; set; }
        public string[] Permissoes { get; set; }
        public string[] Proibicoes { get; set; }
        public int? PerfilID { get; set; } = 0;

        public Pnukee.ERP.Interfaces.BackEnd.Auth.NovoOperador ToDTO(int ClienteID)
        {
            var Ret = new Interfaces.BackEnd.Auth.NovoOperador(ClienteID);
            this.Adapt(Ret);
            this.Nome = this.Nome.PCase();
            return Ret;
        }
    }
}
