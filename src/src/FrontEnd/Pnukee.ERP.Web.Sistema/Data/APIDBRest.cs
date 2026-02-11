
using Newtonsoft.Json;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Web;
using Serilog;

namespace Pnukee.ERP.Web.Sistema.Data
{
    internal class APIDBRest
    {
        private int _RequestTimeOut;
        private static APIDBRest _APIPublica;
        private static APIDBRest _APIPrivada;

        public Uri BaseUrl { get; }

        public int RequestTimeout
        {
            get => (_RequestTimeOut > 0) ? _RequestTimeOut : 15000;
            set => _RequestTimeOut = value;
        }

        public ILogger Log { get; }

        private APIDBRest(Uri BaseUrl, int RequestTimeout, ILogger Log)
        {
            this.BaseUrl = BaseUrl ?? throw new ArgumentNullException(nameof(BaseUrl));
            this.RequestTimeout = RequestTimeout;
            this.Log = Log;
        }

        public RetornoDeOperacao<string> Get(string Token, int Versao, string EndPoint)
        {
            var RequestInfo = this.GerarRequestInfo(HttpGetMetodos.GET, Token, Versao, EndPoint);
            return TratarResposta(RequestInfo.URL.Get(RequestInfo));
        }



        public RetornoDeOperacao<string> Delete(string Token, int Versao, string EndPoint)
        {
            var RequestInfo = this.GerarRequestInfo(HttpGetMetodos.GET, Token, Versao, EndPoint);
            return TratarResposta(RequestInfo.URL.Get(RequestInfo));
        }

        public RetornoDeOperacao<string> PostJson<T>(string Token, int Versao, string EndPoint, T ParamObj)
        {
            var Json = JsonConvert.SerializeObject(ParamObj);
            return TratarResposta(this.PostJson(Token, Versao, EndPoint, Json));
        }

        public RetornoDeOperacao<string> PostJson(string Token, int Versao, string EndPoint, string Json)
        {
            var RequestInfo = this.GerarJsonRequestInfo(HttpPostMetodos.POST, Token, Versao, EndPoint, Json);
            return TratarResposta(RequestInfo.URL.PostJson(RequestInfo));
        }
        public RetornoDeOperacao<string> PostData(string Token, int Versao, string EndPoint, bool UseMultiPartForm, params IPostData[] PostData)
        {
            var RequestInfo = this.GerarPostRequestInfo(HttpPostMetodos.POST, Token, Versao, EndPoint, UseMultiPartForm, PostData);
            return TratarResposta(RequestInfo.URL.Post(RequestInfo));
        }
        public RetornoDeOperacao<byte[]> PostToBin(string Token, int Versao, string EndPoint, bool UseMultiPartForm, params IPostData[] PostData)
        {
            var RequestInfo = this.GerarPostRequestInfo(HttpPostMetodos.POST, Token, Versao, EndPoint, UseMultiPartForm, PostData);
            return TratarResposta(RequestInfo.URL.PostBin(RequestInfo));
        }



        private FormDataRequestInfo GerarPostRequestInfo(HttpPostMetodos Metodo, string Token, int Versao, string EndPoint, bool UseMultiPartForm, IPostData[] PostData)
        {
            var Url = this.MontarUrl(Versao, EndPoint);

            var RequestInfo = new FormDataRequestInfo(Url, Metodo, UseMultiPartForm)
            {
                Timeout = this.RequestTimeout
            };


            if (!Token.IsNullOrEmpty())
            {
                RequestInfo.Headers.Add("Authorization", "token " + Token);
            }

            ILogger ScopedLogger = Log;
            PostData.ForIn(x =>
            {
                var XFile = x as IPostDataFile;
                if (XFile is null)
                {
                    RequestInfo.PostData.Add(x.Key, x.GetValue().ToString());
                    ScopedLogger = ScopedLogger.AddVar("PostData", x.Key + " = " + x.GetValue().ToString());
                } else
                {
                    RequestInfo.BinDataItens.Add(new PostBinFormItem(x.Key, XFile.FileName, XFile.Stream));
                    ScopedLogger = ScopedLogger.AddVar("PostData [File]", x.Key + " = " + XFile.FileName);
                }

            });

            ScopedLogger
                .AddVar("Url", RequestInfo.URL)
                .AddVar("Methodo", RequestInfo.Metodo)
                .AddVar("Headers", RequestInfo.Headers)
                .ToDebug($"Requisitando: {Url}");

            return RequestInfo;


        }
        private JsonRequestInfo GerarJsonRequestInfo(HttpPostMetodos Metodo, string Token, int Versao, string EndPoint, string Json)
        {
            var Url = this.MontarUrl(Versao, EndPoint);

            var RequestInfo = new JsonRequestInfo(Url, Metodo, Json)
            {
                Timeout = this.RequestTimeout
            };


            if (!Token.IsNullOrEmpty())
            {
                RequestInfo.Headers.Add("Authorization", "token " + Token);
            }

            ILogger ScopedLogger = Log;
            ScopedLogger
                .AddVar("Url", RequestInfo.URL)
                .AddVar("Methodo", RequestInfo.Metodo)
                .AddVar("Headers", RequestInfo.Headers)
                .ToDebug($"Requisitando: {Url}");

            return RequestInfo;


        }

        protected virtual RequestInfo GerarRequestInfo(HttpGetMetodos Metodo, string Token, int Versao, string EndPoint)
        {

            var Url = this.MontarUrl(Versao, EndPoint);

            var RequestInfo = new RequestInfo(Url, Metodo)
            {
                Timeout = this.RequestTimeout
            };


            if (!Token.IsNullOrEmpty())
            {
                RequestInfo.Headers.Add("Authorization", "token " + Token);
            }

            Log.AddVar("RequestInfo", RequestInfo).ToDebug($"Requisitando: {Url}");
            return RequestInfo;
        }

        private Uri MontarUrl(int Versao, string EndPoint)
        {

            var UrlRoot = this.BaseUrl.ToString();
            if (UrlRoot.EndsWith("/"))
            {
                UrlRoot = UrlRoot.InverseRemove(0);
            }

            UrlRoot += "/v" + Versao.ToString();

            if (!EndPoint.StartsWith("/"))
            {
                EndPoint = "/" + EndPoint;
            }

            return new Uri(UrlRoot + EndPoint);

        }


        public static void Init(Uri APIPublicaUrlBase, Uri APIPrivadaUrlBase, int RequestTimeout, ILoggerManager LogManager)
        {
            if (_APIPublica is not null && _APIPrivada is not null)
            {
                if (_APIPublica.BaseUrl.Equals(APIPrivadaUrlBase) && _APIPublica.RequestTimeout.Equals(RequestTimeout) &&
                    _APIPrivada.BaseUrl.Equals(APIPrivadaUrlBase) && _APIPrivada.RequestTimeout.Equals(RequestTimeout))
                {
                    return;
                }
            }

            var LogPublica = LogManager.IniciarContexto("API.Publica");
            var LogPrivada = LogManager.IniciarContexto("API.Privada");

            _APIPublica ??= new APIDBRest(APIPublicaUrlBase, RequestTimeout, LogPublica.CriarLogger());
            _APIPrivada ??= new APIDBRest(APIPrivadaUrlBase, RequestTimeout, LogPrivada.CriarLogger());

        }

        private RetornoDeOperacao<T> TratarResposta<T>(RetornoDeOperacao<T> Resposta)
        {
            if (Resposta.Sucesso)
            {
                var RespostaStr = Resposta.Retorno;
                Log.ToDebug($"Resposta: {RespostaStr:Resposta}");
                return Resposta;
            }


            if (Resposta.Exception is RequestException ReqErro)
            {
                var Erro = ReqErro.RespostaDeErro;
                Log.ToError(ReqErro, $"Resposta: {Erro}");
                return new RetornoDeOperacao<T>(ReqErro.InnerException);

            } else
            {
                var Erro = Resposta.Exception.Message;
                Log.ToError(Resposta.Exception, $"Resposta: {Erro}");
                return Resposta;
            }

        }

        public static APIDBRest Publica => _APIPublica ?? throw new InvalidOperationException("Não é possível usar este método sem antes executar o método Init da classe.");
        public static APIDBRest Privada => _APIPrivada ?? throw new InvalidOperationException("Não é possível usar este método sem antes executar o método Init da classe.");


    }
}
