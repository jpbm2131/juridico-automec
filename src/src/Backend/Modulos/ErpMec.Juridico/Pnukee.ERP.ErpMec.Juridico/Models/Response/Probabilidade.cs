using Pnukee.ERP.Core.Responses.Models;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response
{
    public class Probabilidade : NomeIndex
    {

        public Probabilidade(DTOs.Probabilidade Probabilidade) : base(Probabilidade)
        {
            this.TagBgColor = Probabilidade.TagBgColor;
            this.TagFgColor = Probabilidade.TagFgColor;
        }

        /// <example>
        /// #ff0000
        /// </example>
        public string TagBgColor { get; set; }

        /// <example>
        /// #ffffff
        /// </example>
        public string TagFgColor { get; set; }

    }
}
