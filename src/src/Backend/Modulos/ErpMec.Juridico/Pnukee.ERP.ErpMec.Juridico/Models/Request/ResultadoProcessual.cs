using System.ComponentModel.DataAnnotations;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Request
{
    /// <summary>
    /// Parâmetro de entrada para resultado processual
    /// </summary>
    public class ResultadoProcessual
    {
        [Required(ErrorMessage = "Parâmetro requerido: {0}")]
        public string Nome { get; set; }

        /// <example>#ff0000</example>
        [Required(ErrorMessage = "Parâmetro requerido: {0}")]
        [RegularExpression(@"(?i)^#[0-9A-f]{6}$", ErrorMessage = "O parâmetro {0} deve ter um formato de cor rgb em hexadecimal Ex. #ff0000")]
        public string TagBgColor { get; set; }

        /// <example>#ffffff</example>
        [Required(ErrorMessage = "Parâmetro requerido: {0}")]
        [RegularExpression(@"(?i)^#[0-9A-f]{6}$", ErrorMessage = "O parâmetro {0} deve ter um formato de cor rgb em hexadecimal Ex. #ff0000")]
        public string TagFgColor { get; set; }

        public DTOs.ResultadoProcessual ToDTO(int ClienteID, int RegistroID)
        {

            return new DTOs.ResultadoProcessual()
            {
                ClienteID = ClienteID,
                Nome = this.Nome,
                RegistroID = RegistroID,
                TagBgColor = this.TagBgColor,
                TagFgColor = this.TagFgColor
            };
        }

    }
}
