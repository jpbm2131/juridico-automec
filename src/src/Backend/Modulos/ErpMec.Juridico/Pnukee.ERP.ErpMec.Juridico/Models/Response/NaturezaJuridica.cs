using Pnukee.ERP.Core.Responses.Models;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response
{
    public class NaturezaJuridica : NomeIndex
    {

        public NaturezaJuridica(DTOs.NaturezaJuridica NaturezaJuridica) : base(NaturezaJuridica)
        {
            this.TagBgColor = NaturezaJuridica.TagBgColor;
            this.TagFgColor = NaturezaJuridica.TagFgColor;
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
