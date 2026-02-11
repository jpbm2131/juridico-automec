using Microsoft.Extensions.Configuration;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;
using Serilog;

namespace Pnukee.ERP.Core.BackEnd.Storage;

public abstract class StorageProvider : Objeto, IStorageProvider
{
    public IConfiguration Configuration { get; }

    protected StorageProvider(IConfiguration Configuration)
    {
        this.Configuration = Configuration;
        this.ProviderID = Guid.NewGuid();
        this.OnConfiguration(Configuration);

        this.PrioridadeUpload = 1000;
        this.PrioridadeDownload = 1000;
    }

    protected abstract void OnConfiguration(IConfiguration Configs);

    public Guid ProviderID { get; }

    #region Implementation of IStorageProvider


    public abstract RetOk SalvarArquivo(Arquivo Arquivo);
    public abstract RetornoDeOperacao<byte[]> ObterArquivo(string NomeArquivo);
    public bool Ativo { get; protected set; }
    public abstract string Nome { get; }
    public IConfiguration Configs { get; set; }
    public ILogger Log { get; set; }
    public int PrioridadeUpload { get; set; }
    public int PrioridadeDownload { get; set; }

    #endregion

    protected override string GetToString()
    {
        return "(Storage Provider) " + this.Nome;
    }

    public abstract RetOk ExcluirArquivo(ArquivoInfo Arquivo);
}