using System.Data;
using ExcelDataReader;
using Pnukee.Framework.Net;
using Serilog;

namespace Pnukee.ERP.ErpMec.Recall.ProcessadorDeLista
{
    internal class XLSDataPackSource : Framework.Net.Data.DataPacks.DataPackSource
    {
        public ILogger Log { get; }
        private readonly DataTable _XlsTable;

        public XLSDataPackSource(Stream ArquivoStream, ILogger Log)
        {
            this.Log = Log;
            using IExcelDataReader reader = ExcelReaderFactory.CreateReader(ArquivoStream);
            using var DS = reader.AsDataSet(new ExcelDataSetConfiguration()
            {
                UseColumnDataType = false,
                ConfigureDataTable = (TableReader) => new ExcelDataTableConfiguration()
                {
                    UseHeaderRow = true
                }
            });

            _XlsTable = DS.Tables[0];
        }

        #region Overrides of DataPackSource

        protected override RetornoDeOperacao<DataTable> ObterTabelaDeDados()
        {
            return new RetornoDeOperacao<DataTable>(_XlsTable);
        }

        protected override void OnDispose()
        {
            _XlsTable.Dispose();
        }

        #endregion
    }
}
