using System.Net;
using Pnukee.ERP.Core.Converters;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.ERP.Web.Models;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Sistema.Data;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Sistema.Services;

public class AuthSvc : ServiceBase
{
    public AuthSvc(Sistema Sistema) : base(Sistema, Sistema.CriarLogger("AuthSvc"))
    {
    }

    public RetornoDeOperacao<ISessao> ObterSessaoPeloToken(string Token)
    {

        var Ret = APIDBRest.Privada.Get(Sistema.Configs.PrivateToken, 1, "/identidades/ObterSessaoPeloToken?Token=" + Uri.EscapeDataString(Token));
        if (!Ret)
        {
            var Ex = Ret.Exception;
            if (Ret.Exception is WebException && Ret.Exception.InnerException is not null)
            {
                Ex = Ret.Exception.InnerException;
            }
            Log.ToError(Ex, $"Não foi possível obter dados da sessão pelo token.", new LogProp("Token", Token));
            return Ret.To<ISessao>();
        }

        var APIData = new APIRet<Sessao>(Ret.Retorno, new EnumInfoToEnumJsonConverter<ClassesDeAcesso>());
        return new RetornoDeOperacao<ISessao>(APIData.Data);
    }


    public void PingSessao(ISessao Sessao)
    {

    }

    public void Logoff(ISessao Sessao)
    {
        APIDBRest.Publica.Get(Sessao.Token, 1, "/identidades/finalizarsessao");
    }
}