using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Juridico.DTOs
{
    public class OperadorDeModulo : IObjetoDeCliente
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public bool Bloqueado { get; set; }

        public int ClienteID { get; set; }
        public string[] Permissoes { get; set; }
        public string[] Proibicoes { get; set; }
        public int? PerfilID { get; set; } = 0;
    }
}
