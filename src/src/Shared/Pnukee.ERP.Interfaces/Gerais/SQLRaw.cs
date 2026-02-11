using Pnukee.Framework.Net.Data.BD.SelectBuilder;

namespace Pnukee.ERP.Interfaces.Gerais
{
    public class SQLRaw : ISQLProvider
    {
        private string _SQL;

        public SQLRaw(string SQL)
        {
            if (string.IsNullOrWhiteSpace(SQL)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(SQL));
            _SQL = SQL;
        }
        #region Implementation of ISQLProvider

        public string ObterSQL()
        {
            return this.ToString();
        }


        #endregion

        public override string ToString()
        {
            return _SQL;
        }
    }
}
