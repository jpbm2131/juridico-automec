using Pnukee.ERP.Core.Responses.Models;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response
{
    public class ResultadoProcessual : NomeIndex
    {

        public ResultadoProcessual(DTOs.ResultadoProcessual Resultado) : base(Resultado)
        {
            this.TagBgColor = Resultado.TagBgColor;
            this.TagFgColor = Resultado.TagFgColor;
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
