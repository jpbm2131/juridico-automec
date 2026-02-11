using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Interfaces.Seguranca;

namespace Pnukee.ERP.Interfaces.BackEnd.Auth
{
    public class Associacao : ObjetoIndexado
    {
        public int OperadorID { get; set; }
        public int ClienteID { get; set; }
        public bool Bloqueado { get; set; }
        public string[] Permissoes { get; set; }
        public string[] Proibicoes { get; set; }
        public ClassesDeAcesso ClasseDeAcesso { get; set; }
        public string HomePage { get; set; }
    }
}
