using Pnukee.ERP.Interfaces.Atributos;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Request
{
    public class PerfilNovo
    {
        [Requerido]
        public string Nome { get; set; }
    }
}
