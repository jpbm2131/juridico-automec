using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.Models
{
    public class NaturezaJuridica : ObjetoNomeIndex, ITagInfo
    {
        public string TagBgColor { get; set; }
        public string TagFgColor { get; set; }
    }
}
