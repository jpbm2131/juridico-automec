using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Interfaces.BackEnd.Arquivos
{
    public class RegistroDeArquivo : ArquivoInfo
    {
        public DateTime data { get; set; }
        public DateTime Expiracao { get; set; }
        public ArquivoStoredStatus Status { get; set; }
        public string CloudName { get; set; }
    }
}
