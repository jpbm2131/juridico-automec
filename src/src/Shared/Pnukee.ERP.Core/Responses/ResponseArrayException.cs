using System.Globalization;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Core.Responses;

public class ResponseArrayException<T> : ResponseArrayResult<T> where T : IEnumerable<IResponseModel>
{
    [System.Text.Json.Serialization.JsonIgnore]
    protected Guid ErrorID { get; set; }

    public ResponseArrayException(Exception Exception, int StatusCode, HttpContext Context, bool IgnorarRegistro = false) : this(Exception, StatusCode, new CtxFakeProvier(Context), IgnorarRegistro)
    {

    }

    public class CtxFakeProvier : IHttpContextProvider
    {
        public HttpContext Context { get; }

        public CtxFakeProvier(HttpContext Context)
        {
            this.Context = Context;
        }

        #region Implementation of IHttpContextProvider

        public void SetStatus(int StatusCode)
        {
            this.Context.Response.StatusCode = StatusCode;
        }

        #endregion
    }


    public ResponseArrayException(Exception Exception, int StatusCode, IHttpContextProvider ContextProvider, bool IgnorarRegistro = false) : base(ContextProvider, StatusCode, Exception)
    {


        if (Exception is IExceptionRegistroController ExController)
        {
            IgnorarRegistro = IgnorarRegistro || ExController.IgnorarRegistro;
        }

        this.ErrorID = IgnorarRegistro ? Guid.Empty : Guid.NewGuid();


        if (this.EhCustomException(Exception))
        {
            this.erro = new ExceptionResponseModel(Exception,
                this.ObterUIMensagem(Exception), 0,
                this.ErrorID.ToString());
        } else
        {

            this.erro = new ExceptionResponseModel(Exception, this.ErrorID.ToString(), 0);
        }

        if (!IgnorarRegistro)
        {
            this.RegistrarErro(Exception);
        } else
        {
            this.ErrorID = Guid.Empty;
        }

    }

    private string ObterUIMensagem(Exception Exception)
    {
        if (Exception is UIERPException UIEx)
        {
            return UIEx.UIMensagem;
        }

        var Props = Exception.GetType().GetProperties();
        var Ret = Props.Where(x => x.Name == "UIMessage");
        return Ret.ToArray()[0].GetValue(Exception)?.ToString();
    }

    public ExceptionResponseModel erro { get; }

    [JsonIgnore]
    public string DefaultPath
    {
        get
        {
            var directoryInfo = new FileInfo(System.Reflection.Assembly.GetExecutingAssembly().Location).Directory;
            var Diretorio = directoryInfo.Parent;

            var folder = Path.Combine(Diretorio.ToString(), "ErrorLogs", DateTime.Now.ToString("dd-MM-yyyy"));

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            return folder;
        }
    }

    private async void RegistrarErro(Exception Ex)
    {
        var FilePath = Path.Combine(this.DefaultPath, this.ErrorID.ToString() + ".Log");

        await using StreamWriter Writer = new StreamWriter(FilePath, true);
        await Writer.WriteLineAsync("-----------------------------------------------------------------------------");
        await Writer.WriteLineAsync("Data : " + DateTime.Now.ToString(CultureInfo.CurrentCulture));
        await Writer.WriteLineAsync();


        while (Ex != null)
        {
            await Writer.WriteLineAsync(Ex.GetType().FullName);
            await Writer.WriteLineAsync("Message : " + Ex.Message);
            if (!string.IsNullOrEmpty(Ex.StackTrace))
            {
                await Writer.WriteLineAsync("StackTrace : " + Ex.StackTrace);
            }

            if (Ex.InnerException != null)
            {
                await Writer.WriteLineAsync("InnerException:");
            }

            await Writer.WriteLineAsync();
            var Cfgs = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                Formatting = Formatting.Indented
            };

            var JSON = JsonConvert.SerializeObject(Ex, Cfgs);
            await Writer.WriteLineAsync("JSON: " + "\n" + JSON);

            Ex = Ex.InnerException;
        }
    }


    private bool EhCustomException(Exception Exception)
    {
        var Props = Exception.GetType().GetProperties();
        var Ret = Props.Where(x => x.Name is "UIMensagem" or "TraceID");
        return Ret.Any();
    }
}