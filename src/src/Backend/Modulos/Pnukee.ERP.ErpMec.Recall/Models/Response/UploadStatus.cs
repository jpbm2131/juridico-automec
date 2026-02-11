using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net.Utils;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response;

#pragma warning disable CS1591

public class UploadStatus : ObjetoIndexado, IResponseModel
{
    public UploadStatus(RegistroDeArquivo Arquivo)
    {
        this.RegistroID = Arquivo.RegistroID;
        this.Expiracao = Arquivo.Expiracao;
        this.NomeArquivo = Arquivo.Nome;
        this.ArquivoCode = Randomizes.GerarLocalizador(Arquivo.RegistroID, Randomizes.NumeroRandomico(15, 20));
    }

    public string NomeArquivo { get; set; }
    public DateTime Expiracao { get; set; }
    public string ArquivoCode { get; set; }

    public static UploadStatusParaDownload ToUploadStatusParaDownload(RegistroDeArquivo Arquivo)
    {

        return new UploadStatusParaDownload(Arquivo);

    }
}