using Microsoft.AspNetCore.Http;
using Pnukee.ERP.Web.Models.Acesso;

namespace Pnukee.ERP.Web.Pages;

public interface IAutenticador
{
    void SetContext(HttpContext HttpContext);
    ISessao Autenticar(bool AutoRedirect);
}