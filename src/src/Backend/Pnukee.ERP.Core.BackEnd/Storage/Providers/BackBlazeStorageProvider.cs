using System.Text;
using System.Text.RegularExpressions;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Bytewizer.Backblaze.Client;
using Bytewizer.Backblaze.Models;
using Microsoft.Extensions.Configuration;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Core.BackEnd.Storage;

public class BackBlazeStorageProvider : StorageProvider

{
    public BackBlazeStorageProvider(IConfiguration Configuration) : base(Configuration)
    {
    }
    //Usa: https://github.com/microcompiler/backblaze


    #region Overrides of StorageProvider

    protected override void OnConfiguration(IConfiguration Configs)
    {
        var StorageConfigs = Configs.GetSection("StorageProviders:BackBlaze");
        this.Configs = new BackBlazeConfigs();
        StorageConfigs.Bind(this.Configs);

    }

    public new BackBlazeConfigs Configs { get; set; }

    public override RetOk ExcluirArquivo(ArquivoInfo Arquivo)
    {
        var Key = MontarKey(Arquivo.CloudFilename);
        try
        {
            var Client = ObterClient();

            if (!CheckExists(Client, Key))
            {
                Log.ToWarning($"Foi solicitada a exclusão do arquivo {Arquivo.RegistroID}: Key {Key} porém o mesmo não existe no storage.");
                return new RetOk();
            }

            var deleteObjectRequest = new DeleteObjectRequest
            {
                BucketName = this.Configs.BucketName,
                Key = Key
            };

            var StorageRet = Client.DeleteObjectAsync(deleteObjectRequest).Result;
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

    private bool CheckExists(AmazonS3Client Client, string Key)
    {
        try
        {
            var Request = new GetObjectMetadataRequest()
            {
                BucketName = this.Configs.BucketName,
                Key = Key,
            };

            var ObjMetaData = Client.GetObjectMetadataAsync(Request).Result;
            return ObjMetaData is not null;
        } catch
        {
            return false;
        }

    }

    public override RetOk SalvarArquivo(Arquivo Arquivo)
    {

        var ClientRet = ObterBackBlazeClient();
        if (!ClientRet.Sucesso)
        {
            return ClientRet.ToRetOk();
        }

        var FI = new Bytewizer.Backblaze.Models.FileInfo();

        FI.Add("objeto", Arquivo.MetaData);
        FI.Add("ClienteID", Arquivo.ClienteID.ToString());
        FI.Add("RegistroID", Arquivo.RegistroID.ToString());
        FI.Add("OriginalFilename", Arquivo.OriginalFileName);

        var Request = new UploadFileByBucketIdRequest(Configs.BucketID, MontarKey(Arquivo.CloudFilename))
        {
            FileInfo = FI
        };

        using var Client = ClientRet.Retorno;

        using var stream = new MemoryStream(Arquivo.Dados);
        var results = Client.UploadAsync(Request, stream, null, CancellationToken.None).Result;

        if (!results.IsSuccessStatusCode)
        {
            return new RetOk(new ERPStorageException(results.Error.Message, ErrorCodes.STORAGE_ERROR)
            {
                Tag = results.Error
            });
        }

        Log.ToDebug($"Arquivo {Arquivo.CloudFilename} salvo corretamente.");
        return new RetOk();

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
    private AmazonS3Client ObterClient()
    {

        AWSCredentials Credenciais = new BasicAWSCredentials(Configs.KeyID, Configs.ApplicationKey);

        AmazonS3Config S3Confis = new AmazonS3Config()
        {
            RegionEndpoint = Amazon.RegionEndpoint.APNortheast1,
            ServiceURL = "https://" + Configs.EndPoint,
            ForcePathStyle = true
        };

        return new AmazonS3Client(Credenciais, S3Confis);

    }
    private string SanitizeParte(string Parte)
    {
        var R = new Regex(@"[^a-z0-9\\!\-_\.\(\)]+");
        return R.Replace(Parte, "-");
    }
    private RetornoDeOperacao<BackblazeClient> ObterBackBlazeClient()
    {
        var Client = new BackblazeClient();
        try
        {
            Client.Connect(Configs.KeyID, Configs.ApplicationKey);
            return new RetornoDeOperacao<BackblazeClient>(Client);

        } catch (Exception e)
        {
            return new RetornoDeOperacao<BackblazeClient>(e);
        }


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

    public override string Nome => "BackBlaze";

    #endregion

    public class BackBlazeConfigs
    {
        public string KeyID { get; set; }
        public string KeyName { get; set; }
        public string ApplicationKey { get; set; }
        public string BucketID { get; set; }
        public string Prefixo { get; set; }
        public string EndPoint { get; set; }
        public string BucketName { get; set; }
    }


}