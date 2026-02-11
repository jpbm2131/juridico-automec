using Pnukee.ERP.Interfaces.Atributos;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Request
{
    public class PerfilDeOperador
    {
        [Requerido()]
        public string Nome { get; set; }
    }
}
