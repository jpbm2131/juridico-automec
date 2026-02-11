using System.Diagnostics;
using Pnukee.ERP.Core.Logs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Web;
using Serilog;

namespace Pnukee.ERP.Web.Sistema.Rest
{
    public abstract class RestAPIBase
    {
        protected Uri APIUrlBase { get; }
        public Uri MockAPIUrlBase { get; }
        public ILogger Log { get; }

        public bool Mock { get; set; }

        protected RestAPIBase(Uri APIUrlBase, Uri MockAPIUrlBase, ILogger Logger)
        {
            this.APIUrlBase = APIUrlBase ?? throw new ArgumentNullException(nameof(APIUrlBase));

#if DEBUG
            this.MockAPIUrlBase = MockAPIUrlBase;
            this.Log = Logger;
#endif

        }

        protected RetornoDeOperacao<string> DoGet(string EndPoint, int Versao, string Token)
        {

            var FinalEndPoint = this.MapEndPoint(EndPoint, Versao);


            var RI = new RequestInfo(FinalEndPoint);

            if (!Token.IsNullOrEmpty())
            {
                RI.Headers.Add("Authorization", "token " + Token);
            }

            Log
                .AddVar("Url", RI.URL)
                .AddVar("Methodo", RI.Metodo)
                .AddVar("Headers", RI.Headers)
                .ToInformation($"Requisitando: {FinalEndPoint}");

            var ST = new Stopwatch();
            ST.Start();

            var Ret = FinalEndPoint.Get(RI);

            ST.Stop();

            if (!Ret)
            {
                Log.AddVar("Elapsed ", ST.Elapsed.TotalMilliseconds.ToNumeralString() + " ms").ToError(Ret.Exception, $"Erro ocorrido consumindo o Endpoint {FinalEndPoint.ToString():EndPoint}");
            } else
            {
                Log.AddVar("Elapsed ", ST.Elapsed.TotalMilliseconds.ToNumeralString() + " ms").AddVar("Retorno", Ret.Retorno).ToInformation($"Resposta do endpoint: {FinalEndPoint.ToString():EndPoint} obtida com sucesso");
            }

            Mock = false;
            return Ret;
        }

        private Uri MapEndPoint(string EndPoint, int Versao)
        {
            if (string.IsNullOrWhiteSpace(EndPoint)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(EndPoint));

            var Base = this.APIUrlBase.ToString();

            if (Mock)
            {
                if (this.MockAPIUrlBase is not null)
                {
                    Base = this.MockAPIUrlBase.ToString();
                }
            }


            if (Base.EndsWith("/"))
            {
                Base = Base.InverseRemove(0);
            }

            if (!EndPoint.StartsWith("/"))
            {
                EndPoint = "/" + EndPoint;
            }

            return new Uri(Base + "/v" + Versao + EndPoint);

        }
    }
}
