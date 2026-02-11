namespace Pnukee.ERP.API.Inicializacao;

public class SwaggerSetupInfoEndPoint
{
    public SwaggerSetupInfoEndPoint(string Endpoint, string Nome)
    {
        this.EndPoint = Endpoint ?? throw new ArgumentNullException(nameof(Endpoint));
        this.Nome = Nome ?? throw new ArgumentNullException(nameof(Nome));
    }

    public string EndPoint { get; }
    public string Nome { get; }
}