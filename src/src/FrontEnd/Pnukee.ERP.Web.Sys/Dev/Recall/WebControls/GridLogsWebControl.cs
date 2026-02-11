using System;
using System.Collections;
using System.Collections.Generic;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.WebControls;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls
{
    public class GridLogsWebControl<T> : GridWebControlBase where T : Enum
    {
        private readonly LogModelo<T>[] _Logs;

        public GridLogsWebControl(LogModelo<T>[] Logs) : base(false, false, false)
        {
            _Logs = Logs;
            this.AddClass("c-grid-historico table-sm" + " logs-" + typeof(T).Name.ToLowerInvariant());

        }

        #region Overrides of GridWebControlBase

        protected override IEnumerable ObterDadosDoGrid()
        {
            return _Logs;
        }

        protected override TBody CriarBody()
        {

            var TRList = new List<TR>();
            foreach (var LogItem in _Logs)
            {

                var TDData = new TD(LogItem.Data.ToString("g"));
                var TDStatus = new TD(new WebControl("span", $"badge badge-status-{Convert.ToInt32(LogItem.Status)}").InserirTexto(LogItem.Status.ToNome()));
                var TDNome = new TD(SafeOperadorNome(LogItem));
                var TDMsg = new TD(LogItem.Log);

                TRList.Add(new TR(TDData, TDStatus, TDNome, TDMsg));

            }

            return new TBody(TRList.ToArray());

        }

        private string SafeOperadorNome(LogModelo<T> LogItem)
        {
            return (LogItem.Operador is null) ? "<i>Sistema</i>" : LogItem.Operador.Nome;
        }


        protected override THeader CriarHeader()
        {
            return new THeader(TableHeaderRow.Gerar("Data", "Status", "Operador", "Info"));
        }

        protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            DefaultConfigs.ZebradoLinhas = false;
            return DefaultConfigs;

        }

        #endregion
    }
}
