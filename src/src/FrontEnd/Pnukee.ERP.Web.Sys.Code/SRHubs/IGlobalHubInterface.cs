namespace Pnukee.ERP.Web.Sys.Code.SRHubs
{
    public interface IGlobalHubInterface
    {
        public Task OnNovaMensagemDeChat(string Mensagem);
        public Task OnNovaAtividade(string Mensagem);
        public Task Register(string ConexaoID);
    }
}
