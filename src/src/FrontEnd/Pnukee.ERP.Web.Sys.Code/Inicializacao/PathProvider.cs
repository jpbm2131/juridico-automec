using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace Pnukee.ERP.Web.Sys.Code.Inicializacao
{
    public interface IPathProvider
    {
        string MapAsstetsPath(string Path);
    }

    public class PathProvider : IPathProvider
    {
        private readonly IWebHostEnvironment _HostEnvironment;

        public PathProvider(IWebHostEnvironment environment)
        {
            _HostEnvironment = environment;
        }

        public string MapAsstetsPath(string Path)
        {

            Path = Path.Replace("/", "\\");
            if (Path.StartsWith("\\"))
            {
                Path = Path.Remove(0, 1);
            }

            var Root = _HostEnvironment.WebRootPath;
            if (Root.IsNullOrEmpty())
            {
                Root = _HostEnvironment.ContentRootPath;
            }

            if (!Root.EndsWith("\\"))
            {
                Root += "\\";
            }

            string filePath = System.IO.Path.Combine(Root, Path);
            return filePath;
        }
    }

    public static class PathProviderExtensions
    {
        public static void UsePathProvider(this IServiceCollection Services)
        {
            Services.AddSingleton<IPathProvider, PathProvider>();
        }
    }
}
