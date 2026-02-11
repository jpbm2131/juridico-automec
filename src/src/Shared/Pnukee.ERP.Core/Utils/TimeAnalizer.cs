using System.Diagnostics;
using Pnukee.ERP.Core.Logs;
using Serilog;

namespace Pnukee.ERP.Core.Utils
{
    public class TimeAnalizer : IDisposable
    {
        private readonly Stopwatch timer = new Stopwatch();
        private readonly string benchmarkName;
        private readonly ILogger _Log;
        private bool _Disposed;

        public TimeAnalizer(string benchmarkName, ILogger Log)
        {
            this.benchmarkName = benchmarkName;
            _Log = Log;
            timer.Start();
        }
        public TimeAnalizer(string benchmarkName)
        {
            this.benchmarkName = benchmarkName;
            timer.Start();
        }

        public void Dispose()
        {
            if (_Disposed) return;
            _Disposed = true;

            timer.Stop();
            if (_Log is not null)
            {
                _Log.ToDebug($"({benchmarkName}) - Processo total: {timer.Elapsed.TotalMilliseconds} ms.");
            }
            Debug.WriteLine($"{benchmarkName} {timer.Elapsed}");
        }

        public TimeSpan Elapsed => timer.Elapsed;

        public void DisplayElapsed()
        {
            if (_Log is not null)
            {
                _Log.ToDebug($"({benchmarkName}) - Tempo decorrido: {timer.Elapsed.TotalMilliseconds} ms.");
            }
            Debug.WriteLine($"{benchmarkName} {timer.Elapsed}");
        }
    }
}
