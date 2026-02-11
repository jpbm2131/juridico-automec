namespace Pnukee.ERP.API.Inicializacao;

public class SwaggerSetupInfo
{
    public SwaggerSetupInfo(string Titulo, int Versao, string Route, SwaggerSetupInfoEndPoint JsonEndPoint, string JSInject = null, string CSSInject = null)
    {
        this.JsonEndPoint = JsonEndPoint ?? throw new ArgumentNullException(nameof(JsonEndPoint));
        this.Titulo = Titulo ?? throw new ArgumentNullException(nameof(Titulo));
        this.Route = Route ?? throw new ArgumentNullException(nameof(Route));
        this.Versao = Versao;
        this.JSInject = JSInject;
        this.CSSInject = CSSInject;
    }

    public SwaggerSetupInfoEndPoint JsonEndPoint { get; }
    public string Titulo { get; }
    public string Route { get; }
    public int Versao { get; }
    public string JSInject { get; }
    public string CSSInject { get; }
}