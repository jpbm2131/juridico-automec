using Pnukee.ERP.Core.Logs;
using Serilog;

namespace Pnukee.ERP.Core.BackEnd.Sistema
{
    public class BDLogAdapter : Pnukee.Framework.Net.Data.BD.IBDConectorLogger
    {
        public ILogger Log { get; }

        public bool Enabled { get; set; }
        public bool SomenteSQL { get; set; }

        public BDLogAdapter(ILogger Log)
        {
            Enabled = true;
            SomenteSQL = true;
            this.Log = Log;
        }
        #region Implementation of IBDConectorLogger

        public void Info(string Mensagem)
        {
            if (!Enabled) return;
            if (SomenteSQL) return;
            Log.Information(Mensagem);
        }

        public void Debug(string Mensagem)
        {
            if (!Enabled) return;
            if (SomenteSQL) return;
            //Log.Debug(Mensagem);
        }

        public void Erro(Exception Exception)
        {
            if (!Enabled) return;
            if (SomenteSQL) return;
            Log.ToError(Exception);
        }

        public void Erro(string Mensagem)
        {
            if (!Enabled) return;
            if (SomenteSQL) return;
            Log.Error(Mensagem);
        }

        public void Alert(string Mensagem)
        {
            if (!Enabled) return;
            if (SomenteSQL) return;
            Log.Warning(Mensagem);
        }

        public void Sucesso(string Mensagem)
        {
            if (!Enabled) return;
            if (SomenteSQL) return;
            Log.Information(Mensagem);
        }

        public void SQL(string SQL)
        {
            if (!Enabled) return;
            //Log.Verbose(SQL);
        }

        #endregion
    }
}
