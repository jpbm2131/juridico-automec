using Pnukee.ERP.Interfaces.Atributos;

namespace Pnukee.ERP.ErpMec.Recall.Models.Request
{
    public class AlteracaoDePermissaInfo
    {
        [Requerido()]
        public string Permissao { get; set; }

        [Requerido()]
        public bool Habilidada { get; set; }
    }
}
