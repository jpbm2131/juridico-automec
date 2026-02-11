using System.ComponentModel.DataAnnotations;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Request
{
    public class Unidade
    {

        [Required(ErrorMessage = "Parâmetro requerido: {0}")]
        public string Nome { get; set; }


        public DTOs.Unidade ToDTO(int ClienteID, int RegistroID)
        {

            return new DTOs.Unidade()
            {
                ClienteID = ClienteID,
                Nome = this.Nome,
                RegistroID = RegistroID,
            };
        }

    }
}
