using Pnukee.ERP.Web.Models.Identidades;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Models.Chat
{
    public interface Mensagem : IObjetoIndexado
    {
        public Operador Emissor { get; set; }
        public DateTime Data { get; set; }
        public string Mensagem { get; set; }
        public Media Media { get; set; }


    }
}
