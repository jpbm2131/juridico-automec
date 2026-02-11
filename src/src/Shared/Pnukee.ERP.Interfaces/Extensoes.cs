using Pnukee.Framework.Net;

namespace Pnukee.ERP.Interfaces
{
    public static class Extensoes
    {
        public static string ToSQLList(this int[] IDs)
        {
            if (IDs.SafeCount() == 0) return string.Empty;
            return string.Join(",", IDs.Select(x => x.ToString()).Distinct().ToArray());
        }

    }
}
