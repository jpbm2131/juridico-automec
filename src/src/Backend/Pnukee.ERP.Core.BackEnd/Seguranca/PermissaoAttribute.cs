using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace Pnukee.ERP.Core.BackEnd.Seguranca;

public class PermissaoAttribute : TypeFilterAttribute
{
    public string ClaimName { get; }
    public string ClaimValue { get; }
    public ModosDeAgregacao Modo { get; set; }
    public bool PermissaoMultipla { get; set; }

    public PermissaoAttribute(string ClaimName, string ClaimValue) : base(typeof(ClaimFilter))
    {
        this.ClaimName = ClaimName;
        this.ClaimValue = ClaimValue;

        this.Modo = ModosDeAgregacao.TODAS_AS_PERMISSOES;

        Arguments = new object[]
        {
            new ClaimEx(ClaimName, ClaimValue)
            {
                Modo = ModosDeAgregacao.TODAS_AS_PERMISSOES
            }
        };
    }
    public PermissaoAttribute(string ClaimName, ModosDeAgregacao Modo, params string[] ClaimValues) : base(typeof(ClaimFilter))
    {
        this.ClaimName = ClaimName;
        this.ClaimValue = string.Join(',', ClaimValues);

        this.Modo = Modo;
        this.PermissaoMultipla = true;

        Arguments = new object[]
        {
            new ClaimEx(ClaimName, ClaimValue)
            {
                 Modo = Modo,
                 PermissaoMultipla = true
            }
        };
    }
}

public enum ModosDeAgregacao
{
    TODAS_AS_PERMISSOES,
    UMA_DAS_PERMISSOES
}

public class ClaimEx : Claim
{
    public ClaimEx(BinaryReader reader) : base(reader)
    {
    }

    public ClaimEx(BinaryReader reader, ClaimsIdentity subject) : base(reader, subject)
    {
    }

    protected ClaimEx(Claim other) : base(other)
    {
    }

    protected ClaimEx(Claim other, ClaimsIdentity subject) : base(other, subject)
    {
    }

    public ClaimEx(string type, string value) : base(type, value)
    {
    }

    public ClaimEx(string type, string value, string valueType) : base(type, value, valueType)
    {
    }

    public ClaimEx(string type, string value, string valueType, string issuer) : base(type, value, valueType, issuer)
    {
    }

    public ClaimEx(string type, string value, string valueType, string issuer, string originalIssuer) : base(type, value, valueType, issuer, originalIssuer)
    {
    }

    public ClaimEx(string type, string value, string valueType, string issuer, string originalIssuer, ClaimsIdentity subject) : base(type, value, valueType, issuer, originalIssuer, subject)
    {
    }

    public ModosDeAgregacao Modo { get; set; }
    public bool PermissaoMultipla { get; set; }
}