using Microsoft.Extensions.Configuration;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Core.Utils;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.ERP.Notificacoes.Notificadores;
using Pnukee.Framework.Net;
using Serilog;

namespace Pnukee.ERP.Core.BackEnd.Storage
{
    public class StorageManager : IStorageProvider
    {
        public StorageProvider[] _StorageProviders { get; }
        public Sistema.Sistema Sistema { get; }

        public StorageManager(StorageProvider[] StorageProviders, Sistema.Sistema Sistema)
        {

            this.Sistema = Sistema;
            this.LogContext = Sistema.IniciarLogger("Storage Manager");
            this.Log = LogContext.CriarLogger();

            StorageProviders.ForIn(x =>
            {
                var Ctx = Sistema.IniciarLogger("Storage Manager");
                x.Log = Ctx.CriarLogger(x.Nome);
            });

            this.UploadStorageProviders = StorageProviders.OrderBy(x => x.PrioridadeUpload).ToArray();
            this.DownloadStorageProviders = StorageProviders.OrderBy(x => x.PrioridadeDownload).ToArray();

        }

        public StorageProvider[] DownloadStorageProviders { get; set; }

        public StorageProvider[] UploadStorageProviders { get; set; }

        public ILogger Log { get; set; }
        public int PrioridadeUpload { get; set; }
        public int PrioridadeDownload { get; set; }

        protected ILoggerManager LogContext { get; private set; }


        #region Implementation of IStorageProvider

        private void SalvarArquivoAsync(Arquivo Arquivo, Guid[] IgnorarProviders)
        {

            Task.Run(() =>
            {
                var StorageBackupProviders = this.UploadStorageProviders.Where(x => !IgnorarProviders.Contains(x.ProviderID));
                foreach (var StorageProvider in StorageBackupProviders)
                {
                    using var TA = new TimeAnalizer("Storage", this.Log.AddVar("Storage", StorageProvider.Nome).AddVar("FileName", Arquivo.OriginalFileName));
                    var Ret = StorageProvider.SalvarArquivo(Arquivo);
                    TA.Dispose();

                    if (!Ret)
                    {
                        Log.AddVar("Arquivo_MetaData", Arquivo.MetaData).ToError(Ret.Exception, $"Não foi possível salvar um arquivo no Storage {StorageProvider.Nome}.");
                        var Notificacao = new NTFAdminInfoErro(
                            "Erro de Storage",
                            $"Não foi possível salvar um arquivo no storage {StorageProvider.Nome}.\nPor favor verifique se o problema voltar a ocorrer",
                            Ret.Exception)
                        {
                            Tag = Arquivo
                        };

                        Notificacao.ExtenderEmail(Sistema.Notificador.EmailGerencial);

                        Sistema.Notificador.AdicionarNotificacao(Notificacao);
                    }

                }

            });

        }

        public RetOk SalvarArquivo(Arquivo Arquivo)
        {

            var ProviderParaIgnorar = new List<Guid>();

            var Salvo = false;
            var IDx = 0;
            var Erro = false;



            while (!Salvo && !Erro)
            {
                if (IDx == UploadStorageProviders.Length)
                {
                    Erro = true;
                    continue;
                }
                var Storage = UploadStorageProviders[IDx];

                using var TA = new TimeAnalizer("Storage", this.Log.AddVar("Storage", Storage.Nome).AddVar("FileName", Arquivo.OriginalFileName));
                var Ret = Storage.SalvarArquivo(Arquivo);
                TA.Dispose();

                Salvo = Ret.IsOk;
                ProviderParaIgnorar.Add(Storage.ProviderID);
                IDx++;

                if (!Salvo)
                {

                    Log.AddVar("Arquivo_MetaData", Arquivo.MetaData).ToError(Ret.Exception, $"Não foi possível salvar um arquivo no Storage {Storage.Nome}.");
                    var Notificacao = new NTFAdminInfoErro("Erro de Storage", $"Não foi possível salvar um arquivo no storage {Storage.Nome}.\nPor favor verifique se o problema voltar a ocorrer", Ret.Exception);
                    Notificacao.ExtenderEmail(Sistema.Notificador.EmailGerencial);

                    Sistema.Notificador.AdicionarNotificacao(Notificacao);
                }


            }

            if (Erro)
            {
                var Notificacao = new NTFErroCritico(
                    "Erro Crítico (Storage)",
                    "Ocorreu um erro crítico no sistema.\nNão foi possível salvar um arquivo em nenhum provedor de storage.")
                {
                    Tag = Arquivo
                };
                Sistema.Notificador.AdicionarNotificacao(Notificacao);
                Sistema.Notificador.EnviarNotificacoes();
                return new RetOk(new ERPException("Não foi possível salvar o arquivo em nenhum provedor de storage", ErrorCodes.NENHUM_STORAGE_DISPONIVEL));
            }

            this.SalvarArquivoAsync(Arquivo, ProviderParaIgnorar.ToArray());
            Sistema.Notificador.EnviarNotificacoes();

            return new RetOk();

        }

        public RetornoDeOperacao<byte[]> ObterArquivo(string CloudFilename)
        {
            foreach (var Storage in DownloadStorageProviders)
            {

                var Ret = Storage.ObterArquivo(CloudFilename);
                if (Ret)
                {
                    return Ret;
                }
            }

            var Notificacao = new NTFErroCritico(
                "Erro Crítico (Storage)",
                "Ocorreu um erro crítico no sistema.\nNão foi possível obter um arquivo existente no banco mas nenhuma referência em nenhum dos storages.")
            {
                Tag = CloudFilename
            };
            Sistema.Notificador.AdicionarNotificacao(Notificacao);
            Sistema.Notificador.EnviarNotificacoes();


            var Ex = new ERPException("Não foi possível salvar o arquivo em nenhum provedor de storage", ErrorCodes.STORAGE_FILE_NOT_FOUND);
            Log.AddVar("CloudFilename", CloudFilename).ToError(Ex);

            return new RetornoDeOperacao<byte[]>(Ex);

        }

        public bool Ativo => true;

        public string Nome => "Storage Manager";
        public IConfiguration Configs { get; set; }

        #endregion

        public void ExcluirArquivo(ArquivoInfo Arquivo)
        {

            foreach (var StorageProvider in this.DownloadStorageProviders)
            {
                Log.ToVerbose($"Excluindo o arquivo {Arquivo.CloudFilename}/{Arquivo.RegistroID} no Storage {StorageProvider.Nome}");
                using var TA = new TimeAnalizer("Storage", this.Log.AddVar("Storage", StorageProvider.Nome).AddVar("FileName", Arquivo.Nome));

                var Ret = StorageProvider.ExcluirArquivo(Arquivo);

                if (!Ret)
                {
                    Log
                        .AddVar("Arquivo_CloudFilename", Arquivo.CloudFilename)
                        .AddVar("Arquivo_OriginalFileName", Arquivo.Nome)
                        .AddVar("Arquivo_ID", Arquivo.RegistroID)
                        .ToError(Ret.Exception, $"Não foi possível salvar um arquivo no Storage {StorageProvider.Nome}.");

                } else
                {
                    Log.Debug($"Exclusão de Arquivo {Arquivo.CloudFilename}/{Arquivo.RegistroID} processada no Storage {StorageProvider.Nome}");
                }

                TA.Dispose();
            }

        }
    }
}
