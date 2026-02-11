using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Core.Utils;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;

namespace Pnukee.ERP.ErpMec.Recall.Aplicacao
{
    internal partial class RecallAPP
    {

        public EspacoEmDisco ObterEspacoUtilizado(int ClienteID)
        {
            return Service.ObterEspacoUtilizado(ClienteID);
        }
        public ArquivoInfo ObterArquivo(int ArquivoID)
        {
            return Service.ObterArquivoInfoPeloID(ArquivoID);
        }
        public RetornoDeOperacao<RegistroDeArquivoComDownloadCode> SalvarArquivo(int ClienteID, IFormFile Arquivo, int OperadorID, bool ArquivoTemporario, bool Privado)
        {
            using var Tmr = new TimeAnalizer("Upload de Arquivo");



            using var FileStream = new MemoryStream();
            Arquivo.CopyTo(FileStream);
            FileStream.Position = 0;

            this.Log.ToVerbose($"Iniciando o upload de arquivo", new[]
            {
                new LogProp("Arquivo", Arquivo.FileName),
                new LogProp("Tamanho", FileStream.Length),
                new LogProp("Temporario", ArquivoTemporario)
            });

            using var Trans = IniciarTransacao(Service);

            var Configs = Service.ObterConfigsDoCliente(ClienteID);

            var EspacoEmDisco = Service.ObterEspacoUtilizado(ClienteID);
            if (EspacoEmDisco.EspacoDisponivel < FileStream.Length)
            {
                Trans.Cancelar();
                var Ex = new ERPException("O tamanho do arquivo excede o tamanho disponível da contratação", ErrorCodes.LIMITE_STORAGE_ATINGIDO);
                this.Log.ToError(Ex);
                return new RetornoDeOperacao<RegistroDeArquivoComDownloadCode>(Ex);
            }


            var RegistroDeArquivo = new RegistroDeArquivoComDownloadCode()
            {
                ClienteID = ClienteID,
                Nome = Arquivo.FileName,
                OperadorID = OperadorID,
                Tamanho = FileStream.Length,
                data = DateTime.Now
            };

            if (ArquivoTemporario)
            {
                RegistroDeArquivo.Expiracao = DateTime.Now.AddMinutes(Configs.ExpiracaoDeArquivoMinutos);
            }

            var RetRegistro = Service.RegistrarArquivo(RegistroDeArquivo);
            if (!RetRegistro)
            {
                Trans.Cancelar();
                this.Log.ToError(RetRegistro.Exception, $"Erro registrando o arquivo no banco.");
                return RetRegistro.ToRetornoDeOperacaoException<RegistroDeArquivoComDownloadCode>();
            }


            if (!Privado)
            {
                var Loc = Randomizes.GerarLocalizador(RegistroDeArquivo.RegistroID, 30);
                var RetLoc = Service.SalvarLocalizadoDoArquivo(RegistroDeArquivo.RegistroID, Loc);
                if (!RetLoc)
                {
                    Trans.Cancelar();
                    this.Log.ToError(RetRegistro.Exception, $"Erro registrando o localizador do arquivo no banco.");
                    return RetLoc.ToRetornoDeOperacaoException<RegistroDeArquivoComDownloadCode>();
                }

                RegistroDeArquivo.DownloadCode = Loc;
            }

            this.Log.ToDebug($"Arquivo registrado no banco com {RegistroDeArquivo.RegistroID:RegistroID}");

            var StorageFile = new Arquivo()
            {
                CloudFilename = PASTA_STORAGE + "/" + RegistroDeArquivo.RegistroID + "_" + BitConverter.ToString(Crypto.MD5HashBytes(RegistroDeArquivo.Nome)).ToUpper().Replace("-", ""),
                OriginalFileName = RegistroDeArquivo.Nome,
                Dados = FileStream.ToArray(),
                ClienteID = ClienteID,
                RegistroID = RegistroDeArquivo.RegistroID,
            };

            RegistroDeArquivo.CloudFilename = StorageFile.CloudFilename;
            StorageFile.MetaData = JsonConvert.SerializeObject(RegistroDeArquivo);

            this.Log.Debug($"Nome de arquivo no storage: {StorageFile.CloudFilename}");
            ;

            var Ret = Sistema.Storage.SalvarArquivo(StorageFile);
            if (!Ret.IsOk)
            {
                this.Log.ToError(RetRegistro.Exception, $"Erro salvando o arquivo no storage.");
                RegistroDeArquivo.Status = ArquivoStoredStatus.ERRO;
                Service.RegistrarArquivo(RegistroDeArquivo);
                return Ret.ToRetornoDeOperacaoException<RegistroDeArquivoComDownloadCode>();
            }


            RegistroDeArquivo.CloudName = StorageFile.CloudFilename;
            RegistroDeArquivo.Status = ArquivoTemporario ? ArquivoStoredStatus.ARMAZENADO_TEMPORARIO : ArquivoStoredStatus.ARMAZENADO_CONFIRMADO;
            var RetCloudStatusStore = Service.RegistrarArquivo(RegistroDeArquivo);
            if (!RetCloudStatusStore)
            {
                Trans.Cancelar();
                this.Log.ToError(RetRegistro.Exception, $"Erro registrando o cloudfilename e o status do arquivo no banco.");
                return RetRegistro.ToRetornoDeOperacaoException<RegistroDeArquivoComDownloadCode>();
            }

            this.Log.ToVerbose($"Upload executado corretamente em {Tmr.Elapsed.TotalMilliseconds}.");

            Trans.Confirmar();
            return new RetornoDeOperacao<RegistroDeArquivoComDownloadCode>(RegistroDeArquivo);

        }
        public RetornoDeOperacao<RegistroDeArquivo> SalvarArquivo(RecallIdent Recall, IFormFile Arquivo, int OperadorID)
        {
            using var Trans = IniciarTransacao(Service);
            var Ret = SalvarArquivo(Recall.ClienteID, Arquivo, OperadorID, false, true);
            if (!Ret)
            {
                Trans.Cancelar();
                return Ret.To<RegistroDeArquivo>();
            }


            var RetMap = Service.MapearArquivo(Recall.RegistroID, Ret.Retorno.RegistroID);
            if (!RetMap)
            {
                Trans.Cancelar();
                return RetMap.ToRetornoDeOperacaoException<RegistroDeArquivo>();
            }

            Trans.Confirmar();
            return new RetornoDeOperacao<RegistroDeArquivo>(Ret.Retorno);
        }
        public ArquivoInfo[] OterArquivosDoRecall(RecallIdent Recall)
        {
            return Service.OterArquivosDoRecall(Recall);
        }
        public Arquivo ObterArquivoDoStorage(ArquivoInfo Arquivo)
        {
            return Service.ObterArquivoDoStorage(Arquivo);
        }


    }
}
