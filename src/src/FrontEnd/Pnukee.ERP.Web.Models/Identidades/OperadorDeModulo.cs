

using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Interfaces.Seguranca;

namespace Pnukee.ERP.Web.Models.Identidades
{
    public class OperadorDeModulo : Operador
    {
        public string[] Permissoes { get; set; }
        public object[] Proibicoes { get; set; }
        public ClassesDeAcesso ClasseDeAcesso { get; set; }
        public bool Bloqueado { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime UltimoLogon { get; set; }
        public string Email { get; set; }

        public ObjetoNomeIndex PerfilAssociado { get; set; }
    }
}
