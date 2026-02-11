using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Core.BackEnd.Storage
{
    public class LocalStorageProvider : StorageProvider
    {

        public LocalStorageProvider(IConfiguration Configuration) : base(Configuration)
        {



        }


        #region Overrides of StorageProvider

        protected override void OnConfiguration(IConfiguration Configs)
        {
            this.Caminho = Configs.GetValue<string>("StorageProviders:Local:Caminho");

        }

        public string Caminho { get; set; }

        public override RetOk SalvarArquivo(Arquivo Arquivo)
        {
            var FullName = string.Empty;

            try
            {
                FullName = MontarPath(Arquivo.CloudFilename);
                this.EnsureDir(FullName);

                File.WriteAllBytes(FullName, Arquivo.Dados);
                File.WriteAllText(FullName + ".metadata", Arquivo.MetaData);

                Log.ToDebug($"{Arquivo.OriginalFileName}:{Arquivo.RegistroID} salvo corretamente no caminho: '{FullName}'.");
                return new RetOk();
            } catch (Exception e)
            {

                var Ex = new ERPStorageException($"Não foi possível salvar o arquivo local '{FullName}'", e, ErrorCodes.STORAGE_ERROR);
                Log.ToError(Ex);
                return new RetOk(Ex);
            }

        }

        private void EnsureDir(string FullName)
        {

            var ArquivoInfo = new FileInfo(FullName);

            if (ArquivoInfo.Directory.Exists)
            {
                return;
            }

            ArquivoInfo.Directory.Create();
        }

        private string MontarPath(string CloudFilename)
        {

            if (Caminho.IsNullOrEmpty())
            {
                throw new InvalidOperationException("O caminho não foi definido nas configurações para o provider.");
            }

            if (!Caminho.EndsWith("\\"))
            {
                Caminho += "\\";
            }

            var FullName = Caminho + CloudFilename;
            var Partes = FullName.Split("\\");

            var SB = new StringBuilder();

            var DriveParte = true;
            foreach (var Parte in Partes)
            {
                if (DriveParte)
                {
                    SB.Append(Parte);
                    DriveParte = false;
                    continue;
                }

                SB.Append("\\");
                SB.Append(SanitizeParte(Parte));
            }

            return SB.ToString();
        }
        private string SanitizeParte(string Parte)
        {
            var R = new Regex(@"[^a-zA-Z0-9\!\-_\.\(\) ]+");
            return R.Replace(Parte, "-");
        }
        public override RetornoDeOperacao<byte[]> ObterArquivo(string CloudFilename)
        {

            var FullName = string.Empty;

            try
            {
                FullName = MontarPath(CloudFilename);
                this.EnsureDir(FullName);

                var Data = File.ReadAllBytes(FullName);

                Log.ToDebug($"O {CloudFilename:Arquivo} obtido corretamente do storage {this.Nome:Storage} pelo caminho: '{FullName}'.");
                return new RetornoDeOperacao<byte[]>(Data);
            } catch (Exception e)
            {

                var Ex = new ERPStorageException($"Arquivo  {CloudFilename:Arquivo} não localizado no storage {this.Nome:Storage} pelo caminho: '{FullName}'", e, ErrorCodes.STORAGE_ERROR);
                Log.ToError(Ex);
                return new RetornoDeOperacao<byte[]>(Ex);
            }


        }

        public override string Nome => "Local";
        public override RetOk ExcluirArquivo(ArquivoInfo Arquivo)
        {

            var FullName = string.Empty;

            try
            {
                FullName = MontarPath(Arquivo.CloudFilename);
                var MetaDataFullName = MontarPath(Arquivo.CloudFilename + ".metadata");

                if (File.Exists(FullName))
                {
                    File.Delete(FullName);
                } else
                {
                    Log.ToWarning($"Foi solicitada a exclusão do arquivo {Arquivo.RegistroID}:{FullName:ArquivoPath} porém o mesmo não existe no storage.");
                    return new RetOk();
                }
                if (File.Exists(MetaDataFullName))
                {
                    File.Delete(MetaDataFullName);
                }

                Log.ToDebug($"O arquivo {Arquivo.CloudFilename}:{Arquivo.RegistroID} excluído corretamente no caminho: '{FullName}'.");

                return new RetOk();

            } catch (Exception e)
            {

                var Ex = new ERPStorageException($"Não foi possível salvar o arquivo local '{FullName}'", e, ErrorCodes.STORAGE_ERROR);
                Log.ToError(Ex);
                return new RetOk(Ex);
            }


        }

        #endregion


    }
}
