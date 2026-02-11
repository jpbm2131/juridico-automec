using System.Text;
using Newtonsoft.Json.Linq;
using Pnukee.ERP.Core.Logs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;
using Serilog;

namespace Pnukee.ERP.Web.Bundlers
{
    public class BundleTable
    {



        public BundleTable(ILogger Log, string SiteRootPath, string CDNBase, bool UseBundle, bool Versionar, string[] ModulosJsonBundles)
        {

            if (!CDNBase.IsNullOrEmpty())
            {
                if (!CDNBase.StartsWith("https://"))
                {
                    Log.Error("O CDN deve iniciar com o protocolo https://");
                    throw new InvalidOperationException("O CDN deve iniciar com o protocolo https://");
                }

                if (!CDNBase.EndsWith("/"))
                {
                    CDNBase += "/";
                }
            }


            this.Log = Log;
            this.SiteRootPath = SiteRootPath;
            this.CDNBase = CDNBase;
            this.UseBundle = UseBundle;
            this.Versionar = Versionar;
            this.ModulosJsonBundles = ModulosJsonBundles;
            this.Init();
        }
        private readonly List<Bundle> _Bundles = new List<Bundle>();

        private void Init()
        {
            var PathJson = new DirectoryInfo(this.GetType().Assembly.Location).Parent!.ToString();

            PathJson = Path.Combine(PathJson, "bundleconfig.json");

            if (!File.Exists(PathJson))
            {
                Log.ToWarning($"O arquivo {PathJson:BundleFilePath} não existe");
                return;
            }

            var JEntryes = JArray.Parse(File.ReadAllText(PathJson));

            var ModulosBundles = ProcessarModuloBundles();

            JEntryes.Merge(ModulosBundles);

            Log.ToInformation($"Encontradas {JEntryes:QuantBundeTables} entradas de BundleTables");
            foreach (var JBundle in JEntryes)
            {
                if (JBundle.Type == JTokenType.Object && JBundle["outputFileName"] != null && JBundle["inputFiles"] != null)
                {
                    this.AddBundle(new Bundle(JBundle));
                }
            }


        }

        private JToken[] ProcessarModuloBundles()
        {
            var Ret = new List<JToken>();
            foreach (var ModuloBundle in this.ModulosJsonBundles)
            {
                var Bundle = JArray.Parse(ModuloBundle);
                foreach (var Token in Bundle)
                {
                    ((JObject)Token).Add(new JProperty("Virtual", true));
                    Ret.Add(Token);
                }
            }

            return Ret.ToArray();

        }

        public bool Versionar { get; set; }
        public string[] ModulosJsonBundles { get; }
        public bool UseBundle { get; set; }
        public ILogger Log { get; }
        public string SiteRootPath { get; }
        public string CDNBase { get; }

        private void AddBundle(Bundle Bundle)
        {
            if (Bundle == null) throw new ArgumentNullException(nameof(Bundle));
            _Bundles.Add(Bundle);
        }

        public string RenderBundle(string NomeOrOutputFileName)
        {
            var Bundle = this.Bundles.FirstOrDefault(x => (!string.IsNullOrEmpty(x.Nome) && x.Nome.Equals(NomeOrOutputFileName)) || x.OutputFileName.Equals(NomeOrOutputFileName));
            if (Bundle == null)
            {
                return $"<! Bundle {NomeOrOutputFileName} Não Encontrado -->";
            }

            if (Bundle.Virtual)
            {
                return RenderVirtual(Bundle);
            }
            var SB = new StringBuilder();

            if (this.UseBundle)
            {
                SB.AppendLine(this.RenderFile(Bundle.OutputFileName));
            } else
            {
                foreach (var InputFile in Bundle.InputFiles)
                {
                    SB.AppendLine(this.RenderFile(InputFile.ToLowerInvariant()));
                }
            }

            return SB.ToString();

        }

        private string RenderVirtual(Bundle Bundle)
        {
            var SB = new StringBuilder();

            if (this.UseBundle)
            {
                SB.AppendLine(this.RenderVirtualCDN(Bundle.OutputFileName));
            } else
            {
                foreach (var InputFile in Bundle.InputFiles)
                {
                    if (InputFile.StartsWith("~"))
                    {
                        SB.AppendLine(this.RenderFile(InputFile.ToLowerInvariant()));
                    } else
                    {
                        SB.AppendLine(this.RenderVirtualFile(Bundle, InputFile.ToLowerInvariant()));

                    }

                }
            }

            return SB.ToString();

        }



        private string RenderVirtualFile(Bundle Bundle, string FilePath)
        {
            if (!CDNBase.IsNullOrEmpty())
            {
                return RenderCDN(FilePath);
            }

            if (FilePath.StartsWith("~") || FilePath.StartsWith("#"))
            {
                return RenderFile(FilePath);
            }

            if (FilePath.StartsWith("/"))
            {
                FilePath = FilePath.Remove(0, 1);
            }

            var F = FilePath.Replace("/", "\\");
            if (F.StartsWith("\\"))
            {
                F = F.Remove(0, 1);
            }

            var FVersao = CalcResourceMD5(Bundle, FilePath);

            if (FVersao.IsNullOrEmpty())
            {
                return $"<!-- RESOURCE INEXISTENTE {FilePath} -->";
            }

            if (!this.Versionar)
            {
                FVersao = string.Empty;
            }


            if (F.EndsWith(".js") || F.Contains(".js?"))
            {
                if (FVersao.Length == 0)
                {
                    return $"<script src=\"/{FilePath}\"></script>";
                }

                if (F.EndsWith(".js"))
                {
                    return $"<script src=\"/{FilePath}?v={FVersao}\"></script>";
                }

                return $"<script src=\"/{FilePath}&v={FVersao}\"></script>";

            }

            if (F.EndsWith(".css") || F.Contains(".css?"))
            {
                if (FVersao.Length == 0)
                {
                    return $"<link href=\"/{FilePath}\" rel=\"stylesheet\" type=\"text/css\" />";
                }

                if (F.EndsWith(".css"))
                {
                    return $"<link href=\"/{FilePath}?v={FVersao}\" rel=\"stylesheet\" type=\"text/css\" />";
                }

                return $"<link href=\"/{FilePath}&v={FVersao}\" rel=\"stylesheet\" type=\"text/css\" />";

            }

            return $"<!-- EXTENSÃO NÃO SUPORTADA {FilePath} -->";

        }

        private string CalcResourceMD5(Bundle Bundle, string FilePath)
        {

            if (FilePath.StartsWith("/"))
            {
                FilePath = FilePath.Remove(0, 1);
            }

            var Assembly = AppDomain.CurrentDomain.GetAssemblies().First(x => x.FullName.Equals(Bundle.AssemblyName));

            if (Assembly is null)
            {
                return null;
            }

            var ResName = Bundle.Source + "." + FilePath.Replace(@"/", ".");
            ResName = Assembly.GetManifestResourceNames().FirstOrDefault(x => x.Equals(ResName, StringComparison.OrdinalIgnoreCase));

            if (ResName.IsNullOrEmpty()) return null;

            using Stream stream = Assembly.GetManifestResourceStream(ResName!);

            if (stream is null || stream.Length == 0)
            {
                return null;
            }

            return Crypto.MD5HashString(stream).ToLowerInvariant().Replace("=", "");

        }


        private string RenderVirtualCDN(string BundleOutputFileName)
        {

#if DEBUG
            throw new NotImplementedException();
#else
            return string.Empty;
#endif

        }

        private string RenderFile(string FilePath)
        {
            var DevFile = false;
            var Modulo = false;

            if (!CDNBase.IsNullOrEmpty())
            {
                return RenderCDN(FilePath);
            }

            if (FilePath.StartsWith("~"))
            {
                FilePath = FilePath.Remove(0, 1);
            }

            if (FilePath.StartsWith("%"))
            {
                FilePath = FilePath.Remove(0, 1);
                Modulo = true;
            }
            if (FilePath.StartsWith("#"))
            {
                FilePath = FilePath.Remove(0, 1);
                DevFile = true;
            }

            if (FilePath.StartsWith("/"))
            {
                FilePath = FilePath.Remove(0, 1);
            }

            var RootPath = this.SiteRootPath;
            if (!RootPath.EndsWith("\\"))
            {
                RootPath += "\\";
            }

            var F = FilePath.Replace("/", "\\");

            if (DevFile)
            {
                F = F.Remove(0, "assets".Length);
                F = "dev" + F;



            }

            if (F.StartsWith("\\"))
            {
                F = F.Remove(0, 1);
            }



            var File = new FileInfo(Path.Combine(RootPath, F));

            if (!File.Exists)
            {
                return $"<!-- CAMINHO INEXISTENTE {FilePath} -->";
            }

            var FVersao = string.Empty;

            if (this.Versionar)
            {
                FVersao = File.LastWriteTime.ToString("yyMMddHHMMss") + File.Length.ToString();
            }

            if (F.EndsWith(".js") || F.Contains(".js?"))
            {
                var sModulo = string.Empty;

                if (Modulo)
                {
                    sModulo = "type=\"module\"";
                }

                if (FVersao.Length == 0)
                {
                    return $"<script {sModulo} src=\"/{FilePath}\"></script>";
                }

                if (F.EndsWith(".js"))
                {
                    return $"<script {sModulo} src=\"/{FilePath}?v={FVersao}\"></script>";
                }

                return $"<script {sModulo} src=\"/{FilePath}&v={FVersao}\"></script>";

            }

            if (F.EndsWith(".css") || F.Contains(".css?"))
            {
                if (FVersao.Length == 0)
                {
                    return $"<link href=\"/{FilePath}\" rel=\"stylesheet\" type=\"text/css\" />";
                }

                if (F.EndsWith(".css"))
                {
                    return $"<link href=\"/{FilePath}?v={FVersao}\" rel=\"stylesheet\" type=\"text/css\" />";
                }

                return $"<link href=\"/{FilePath}&v={FVersao}\" rel=\"stylesheet\" type=\"text/css\" />";

            }

            return $"<!-- EXTENSÃO NÃO SUPORTADA {FilePath} -->";

        }

        private string RenderCDN(string FilePath)
        {


            if (FilePath.StartsWith("~"))
            {
                FilePath = FilePath.Remove(0, 1);
            }

            if (FilePath.StartsWith("/"))
            {
                FilePath = FilePath.Remove(0, 1);
            }

            var RootPath = this.SiteRootPath;
            if (!RootPath.EndsWith("\\"))
            {
                RootPath += "\\";
            }


            var F = FilePath.Replace("/", "\\");
            if (F.StartsWith("\\"))
            {
                F = F.Remove(0, 1);
            }

            var File = new FileInfo(Path.Combine(RootPath, F));

            var FVersao = string.Empty;

            if (this.Versionar && File.Exists)
            {
                FVersao = File.LastWriteTime.ToString("yyMMddHHMMss") + File.Length.ToString();
            }

            var AssetUrl = this.CDNBase + FilePath;


            if (F.EndsWith(".js") || F.Contains(".js?"))
            {
                if (FVersao.Length == 0)
                {
                    return $"<script src=\"{AssetUrl}\"></script>";
                }

                if (F.EndsWith(".js"))
                {
                    return $"<script src=\"{AssetUrl}?v={FVersao}\"></script>";
                }

                return $"<script src=\"{AssetUrl}&v={FVersao}\"></script>";

            }

            if (F.EndsWith(".css") || F.Contains(".css?"))
            {
                if (FVersao.Length == 0)
                {
                    return $"<link href=\"{AssetUrl}\" rel=\"stylesheet\" type=\"text/css\" />";
                }

                if (F.EndsWith(".css"))
                {
                    return $"<link href=\"{AssetUrl}?v={FVersao}\" rel=\"stylesheet\" type=\"text/css\" />";
                }

                return $"<link href=\"{AssetUrl}&v={FVersao}\" rel=\"stylesheet\" type=\"text/css\" />";

            }

            return $"<!-- EXTENSÃO NÃO SUPORTADA {FilePath} -->";



        }

        public Bundle[] Bundles => _Bundles.ToArray();

    }
}
