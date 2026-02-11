using System.ComponentModel.DataAnnotations;

namespace Pnukee.ERP.Modulos.Identidades.Models.RequestModels
{
    public class Credenciais
    {

        [Required]
        [RegularExpression(Pnukee.Framework.Net.Cadastal.Contatos.Email.EMAIL_REGEX, ErrorMessage = "Informe um e-mail para o campo usuario.")]
        [DataType(DataType.EmailAddress)]
        public string Usuario { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Senha { get; set; }

    }
}
