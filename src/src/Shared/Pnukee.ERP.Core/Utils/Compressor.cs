using System.IO.Compression;
using System.Text;

namespace Pnukee.ERP.Core.Utils
{
    public class Compressor
    {
        private static void CopyTo(Stream src, Stream dest)
        {
            byte[] bytes = new byte[4096];

            int cnt;

            while ((cnt = src.Read(bytes, 0, bytes.Length)) != 0)
            {
                dest.Write(bytes, 0, cnt);
            }
        }

        public static byte[] Zip(string str)
        {
            var bytes = Encoding.UTF8.GetBytes(str);

            using var msi = new MemoryStream(bytes);
            using var mso = new MemoryStream();
            using (var gs = new GZipStream(mso, CompressionMode.Compress))
            {
                CopyTo(msi, gs);
            }

            return mso.ToArray();
        }
        public static string ZipToBase64(string str)
        {
            return Convert.ToBase64String(Zip(str));
        }

        public static string UnZip(string Base64String)
        {
            var Bytes = Convert.FromBase64String(Base64String);
            return Encoding.UTF8.GetString(UnZip(Bytes));
        }

        public static byte[] UnZip(byte[] bytes)
        {
            using var msi = new MemoryStream(bytes);
            using var mso = new MemoryStream();
            using (var gs = new GZipStream(msi, CompressionMode.Decompress))
            {
                CopyTo(gs, mso);
            }

            return mso.ToArray();
        }

    }
}
