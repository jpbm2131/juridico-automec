using System;
using System.Linq;
using System.Reflection;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.ERP.Web.Sys.Dev.Recall.WebControls;
using Pnukee.ERP.Web.WebControls;
using Serilog;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Code
{
    public static class ModuloGlobal
    {

        private static Type[] _GridVeiculosInnerTablesTypes;
        private static ILogger _Log;

        public static ILoggerManager GlobalLogManager => new LoggerManager(_Log, "Global");

        public static void SetGlobalLog(ILogger Log)
        {
            _Log = Log;
        }

        public static WebControl[] ObterGridVeiculosInnerTables()
        {
            if (_GridVeiculosInnerTablesTypes is null)
            {
                var Types = Assembly.GetExecutingAssembly().GetTypes();
                _GridVeiculosInnerTablesTypes = Types.Where(x =>
                {
                    var EhType = x.IsClass && !x.IsAbstract;
                    if (!EhType) return false;

                    return x.IsAssignableTo(typeof(IGridVeiculosInnerTable));

                }).ToArray();
            }


            return _GridVeiculosInnerTablesTypes.Select(x => (WebControl)Activator.CreateInstance(x)).ToArray();


        }

    }
}
