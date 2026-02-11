using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response;

#pragma warning disable CS1591
public class UploadStatusParaDownload : UploadStatus
{
    public UploadStatusParaDownload(RegistroDeArquivo Arquivo) : base(Arquivo)
    {

    }

    public UploadStatusParaDownload(RegistroDeArquivoComDownloadCode Arquivo, string BaseEndpoint) : base(Arquivo)
    {
        if (!BaseEndpoint.EndsWith("/"))
        {
            BaseEndpoint += "/";
        }

        BaseEndpoint += Arquivo.DownloadCode;

        this.DownloadEndpoint = BaseEndpoint;
    }

    public string DownloadEndpoint { get; set; }
}