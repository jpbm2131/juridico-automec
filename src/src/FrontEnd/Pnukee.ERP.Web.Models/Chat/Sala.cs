using Pnukee.ERP.Web.Models.Identidades;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Models.Chat
{
    public class Sala
    {
        public Operador[] Membros { get; set; }
        public Operador[] Admins { get; set; }
        public string Titulo { get; set; }
        public Mensagem[] UltimasMensagens { get; set; }
        public bool Privada => this.Membros.SafeCount() <= 2;
        public bool Publica => this.Admins.SafeCount() == 0;

    }
}
