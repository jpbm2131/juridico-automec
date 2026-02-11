using Microsoft.AspNetCore.SignalR;
using Pnukee.ERP.Web.Models.Acesso;

namespace Pnukee.ERP.Web.Sys.Code.SRHubs
{
    public class GlobalHub : Hub<IGlobalHubInterface>
    {
        public const string CLIENTE_GRUPO_PREFIX = "CLIENTE_";
        public const string OPERADOR_GRUPO_PREFIX = "OPERADOR_";

        private readonly ISessao _Sessao;

        public GlobalHub(ISessao Sessao)
        {
            _Sessao = Sessao;
        }


        public Task Register(string ConexaoID)
        {
            if (_Sessao is null) return Task.CompletedTask;
            if (_Sessao is Sessao sessao)
            {
                if (sessao.Invalida)
                {
                    return Task.CompletedTask;
                }
            }

            if (_Sessao.Cliente is not null)
            {
                this.Groups.AddToGroupAsync(ConexaoID, CLIENTE_GRUPO_PREFIX + _Sessao.Cliente.RegistroID);
            }

            return this.Groups.AddToGroupAsync(ConexaoID, OPERADOR_GRUPO_PREFIX + _Sessao.Operador.RegistroID);
        }

        public async Task EnviarNotificacao(string Notificacao)
        {
            await Clients.All.OnNovaAtividade(Notificacao);
        }

    }
}
