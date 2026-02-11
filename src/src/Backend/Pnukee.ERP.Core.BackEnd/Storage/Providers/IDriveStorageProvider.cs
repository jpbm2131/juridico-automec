using System.Text;
using System.Text.RegularExpressions;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Configuration;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Core.BackEnd.Storage;

public class IDriveStorageProvider : StorageProvider
{
    public IDriveStorageProvider(IConfiguration Configuration) : base(Configuration)
    {
    }

    public new IDriveConfigs Configs { get; set; }
    public override RetOk ExcluirArquivo(ArquivoInfo Arquivo)
    {

        try
        {
            var S3 = ObterClient();

            var Key = MontarKey(Arquivo.CloudFilename);
            if (!CheckExists(S3, Key))
            {
                Log.ToWarning($"Foi solicitada a exclusão do arquivo {Arquivo.RegistroID}: Key {Key} porém o mesmo não existe no storage.");
                return new RetOk();
            }
            var StorageRet = S3.DeleteObjectAsync(Configs.BucketName, Key).Result;
            S3.DeleteObjectAsync(Configs.BucketName, Key + ".metadata");

            var Status = (int)StorageRet.HttpStatusCode;
            if (!(Status is >= 200 and < 300))
            {
                var Ex = new ERPStorageException("Erro desconhecido excluindo o objeto", ErrorCodes.STORAGE_ERROR);
                Log.ToError(Ex);
                return new RetOk(Ex);
            }

            Log.ToDebug($"O arquivo {Arquivo.CloudFilename}:{Arquivo.RegistroID} excluído corretamente no Storage.");
            return new RetOk();

        } catch (Exception e)
        {
            var Ex = new ERPStorageException("Erro desconhecido excluindo o objeto", e, ErrorCodes.STORAGE_ERROR);
            Log.ToError(Ex);
            return new RetOk(Ex);
        }

    }

    private bool CheckExists(AmazonS3Client S3, string Key)
    {

        try
        {
            var ObjMetaData = S3.GetObjectMetadataAsync(Configs.BucketName, Key).Result;

            if (ObjMetaData.HttpStatusCode != System.Net.HttpStatusCode.OK)
            {
                return false;

            }

            return true;
        } catch
        {
            return false;
        }

    }


    #region Overrides of StorageProvider

    protected override void OnConfiguration(IConfiguration Configs)
    {
        var StorageConfigs = Configs.GetSection("StorageProviders:IDrive");
        this.Configs = new IDriveConfigs();
        StorageConfigs.Bind(this.Configs);
    }

    public override RetOk SalvarArquivo(Arquivo Arquivo)
    {
        using var Stream = new MemoryStream(Arquivo.Dados);

        var Objeto = new PutObjectRequest()
        {
            AutoCloseStream = true,
            BucketName = Configs.BucketName,
            InputStream = Stream,
            Key = MontarKey(Arquivo.CloudFilename),
        };

        var ObjetoMeta = new PutObjectRequest()
        {
            AutoCloseStream = true,
            BucketName = Configs.BucketName,
            InputStream = new MemoryStream(Encoding.UTF8.GetBytes(Arquivo.MetaData)),
            Key = MontarKey(Arquivo.CloudFilename) + ".metadata",
        };

        Objeto.Metadata.Add("clienteid", Arquivo.ClienteID.ToString());
        Objeto.Metadata.Add("registroid", Arquivo.RegistroID.ToString());
        Objeto.Metadata.Add("originalfilename", Arquivo.OriginalFileName.RemoverAcentos());

        try
        {
            var S3 = ObterClient();
            var StorageRet = S3.PutObjectAsync(Objeto).Result;

            S3.PutObjectAsync(ObjetoMeta);


            var Status = (int)StorageRet.HttpStatusCode;
            if (!(Status is >= 200 and < 300))
            {
                return new RetOk(new ERPStorageException("Erro desconhecido salvando o objeto", ErrorCodes.STORAGE_ERROR));
            }

            Log.ToDebug($"Arquivo {Arquivo.CloudFilename} salvo corretamente.");
            return new RetOk();

        } catch (Exception e)
        {
            return new RetOk(new ERPStorageException("Erro desconhecido salvando o objeto", e, ErrorCodes.STORAGE_ERROR));
        }

    }

    private string MontarKey(string CloudFilename)
    {
        if (!Configs.Prefixo.IsNullOrEmpty())
        {
            var Regex = new Regex(@"^[a-z\/-]+$");

            if (!Regex.IsMatch(Configs.Prefixo))
            {
                throw new InvalidOperationException(@"O Prefixo de objeto deve corresponder a ^[a-z\\/-]+$");
            }

        } else
        {
            Configs.Prefixo = string.Empty;
        }


        if (Configs.Prefixo.StartsWith("/"))
        {
            Configs.Prefixo = Configs.Prefixo.Remove(0, 1);
        }

        if (!Configs.Prefixo.EndsWith("/"))
        {
            Configs.Prefixo += "/";
        }


        var Filename = CloudFilename.ToLowerInvariant();

        if (Filename.StartsWith("/"))
        {
            Filename = Filename.Remove(0, 1);
        }


        var Ret = Configs.Prefixo + Filename;

        var Partes = Ret.Split("/");

        var Sanitized = new StringBuilder();

        foreach (var Parte in Partes)
        {
            Sanitized.Append("/");
            Sanitized.Append(this.SanitizeParte(Parte));
        }


        return Sanitized.ToString().Remove(0, 1);

    }

    private string SanitizeParte(string Parte)
    {
        var R = new Regex(@"[^a-z0-9\\!\-_\.\(\)]+");
        return R.Replace(Parte, "-");
    }

    private AmazonS3Client ObterClient()
    {

        AWSCredentials Credenciais = new BasicAWSCredentials(Configs.AccessKey, Configs.SecretKey);

        AmazonS3Config S3Confis = new AmazonS3Config()
        {
            RegionEndpoint = Amazon.RegionEndpoint.APNortheast1,
            ServiceURL = "https://" + Configs.Endpoint,
            ForcePathStyle = true
        };

        return new AmazonS3Client(Credenciais, S3Confis);

    }

    public override RetornoDeOperacao<byte[]> ObterArquivo(string CloudFilename)
    {
        try
        {
            var S3 = ObterClient();
            var StorageRet = S3.GetObjectAsync(Configs.BucketName, MontarKey(CloudFilename)).Result;

            var Status = (int)StorageRet.HttpStatusCode;
            if (!(Status is >= 200 and < 300))
            {
                return new RetornoDeOperacao<byte[]>(new ERPStorageException($"Erro obtendo o objeto {CloudFilename} do storage", ErrorCodes.STORAGE_FILE_NOT_FOUND));
            }

            using var memoryStream = new MemoryStream();
            using var responseStream = StorageRet.ResponseStream;
            responseStream.CopyTo(memoryStream);

            Log.ToDebug($"Arquivo {CloudFilename} obtido corretamente.");

            memoryStream.Position = 0;
            return new RetornoDeOperacao<byte[]>(memoryStream.ToArray());

        } catch (Exception e)
        {
            return new RetornoDeOperacao<byte[]>(new ERPStorageException("Erro desconhecido salvando o objeto", e, ErrorCodes.STORAGE_ERROR));
        }

    }

    public override string Nome => "IDrive";

    #endregion

    public class IDriveConfigs
    {
        public string Endpoint { get; set; }
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
        public string BucketName { get; set; }
        public string Prefixo { get; set; }
    }


}