using Pnukee.ERP.Web.Models.Identidades;

namespace Pnukee.ERP.Web.Models.Acesso
{
    public interface ISessao
    {
        public Operador Operador { get; set; }
        public string Token { get; }
        public Cliente Cliente { get; set; }


    }
}
