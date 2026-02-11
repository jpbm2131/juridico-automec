using Microsoft.Extensions.Configuration;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.Framework.Net;
using Serilog;

namespace Pnukee.ERP.Core.BackEnd.Storage
{
    public interface IStorageProvider
    {

        public RetOk SalvarArquivo(Arquivo Arquivo);

        public RetornoDeOperacao<byte[]> ObterArquivo(string CloudFilename);

        public bool Ativo { get; }
        string Nome { get; }
        public IConfiguration Configs { get; set; }
        public ILogger Log { get; set; }
        public int PrioridadeUpload { get; set; }
        public int PrioridadeDownload { get; set; }
    }
}
