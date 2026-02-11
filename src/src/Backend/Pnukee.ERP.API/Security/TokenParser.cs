namespace Pnukee.ERP.API.Security;

public abstract class TokenParser
{
    public void Assign(EndPointTokenAutenticador Source)
    {
        this.Source = Source;
    }

    public EndPointTokenAutenticador Source { get; set; }

    internal bool AplicarValidacaoDoToken(string Token)
    {
        return ValidarToken(Token);
    }
    protected abstract bool ValidarToken(string Token);


}