using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Pnukee.ERP.Web.Sys.Code.Inicializacao;
namespace Pnukee.ERP.Web.Sys.Code.Middlewares
{
#pragma warning disable CA1416
    public class AvatarGenMiddleware
    {
        private readonly IPathProvider _PathProvider;

        private const string ROOT_PATH = "/images/avatars";
        // Must have constructor with this signature, otherwise exception at run time
        public AvatarGenMiddleware(RequestDelegate next, IPathProvider PathProvider)
        {
            _PathProvider = PathProvider;
            // This is an HTTP Handler, so no need to store next
        }

        public async Task Invoke(HttpContext context)
        {
            context.Response.ContentType = GetContentType();
            await context.Response.BodyWriter.WriteAsync(GenerateResponse(context));
        }

        // ...

        private byte[] GenerateResponse(HttpContext Ctx)
        {

            if (!Ctx.Request.Query.ContainsKey("d") || !Ctx.Request.Query.ContainsKey("u"))
            {
                return File.ReadAllBytes(MapPath("invalid.jpg"));
            }

            var Dt = Ctx.Request.Query["u"].ToString();
            var FilePath = MapPath("\\Def\\" + Dt + ".jpg");

            if (!File.Exists(FilePath))
            {
                return GerarDosDados(Ctx.Request.Query["u"].ToString(), Ctx.Request.Query["d"].ToString());
            }

            return File.ReadAllBytes(FilePath);

        }

        private byte[] GerarDosDados(string UserID, string Data)
        {
            if (Data.Length != 14)
            {
                return File.ReadAllBytes(MapPath("invalid.jpg"));
            }

            var Letra1 = Data[0].ToString();
            var Letra2 = Data[1].ToString();
            var CorBG = "#" + Data.Substring(2, 6);
            var CorFG = "#" + Data.Substring(8, 6);

            try
            {
                var Img = GerarAvatar(Letra1, Letra2, CorBG, CorFG);

                try
                {
                    File.WriteAllBytes(MapPath("\\Def\\" + UserID + ".jpg"), Img);
                } catch
                {
                    Console.WriteLine("Não foi possível gravar o arquivo de avatar");
                }

                return Img;

            } catch
            {
                return File.ReadAllBytes(MapPath("invalid.png"));
            }
        }
        public byte[] GerarAvatar(string PrimeiraLetra, string SegundaLetra, string HexBGColor, string HexForeColor)
        {
            if (SegundaLetra.IsNullOrEmpty()) SegundaLetra = string.Empty;
            var avatarString = $"{PrimeiraLetra}{SegundaLetra}".ToUpper();

            using var bmp = new Bitmap(512, 512);
            var sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;

            var font = new Font("Arial", 270, FontStyle.Bold, GraphicsUnit.Pixel);
            var graphics = Graphics.FromImage(bmp);

            var ForeColor = (Color)new ColorConverter().ConvertFromString(HexForeColor)!;
            graphics.Clear((Color)new ColorConverter().ConvertFromString(HexBGColor)!);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            graphics.DrawString(avatarString, font, new SolidBrush(ForeColor), new RectangleF(0, 25, 512, 512), sf);

            graphics.Flush();

            using var ms = new MemoryStream();
            bmp.Save(ms, ImageFormat.Png);

            return ms.ToArray();
        }
        private string MapPath(string FileName)
        {

            var Root = ROOT_PATH;

            if (!Root.EndsWith("/"))
            {
                Root += "/";
            }

            if (FileName.StartsWith("/"))
            {
                FileName = FileName.Remove(0, 1);
            }

            var PathAsset = Root + FileName;

            var Ret = this._PathProvider.MapAsstetsPath(PathAsset);

            return Ret;

        }

        private string GetContentType()
        {
            return "image/jpeg";
        }
    }

    public static class AvatarGenMiddlewareExtensions
    {
        public static IApplicationBuilder UseAvatarGen(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AvatarGenMiddleware>();
        }
    }
}
