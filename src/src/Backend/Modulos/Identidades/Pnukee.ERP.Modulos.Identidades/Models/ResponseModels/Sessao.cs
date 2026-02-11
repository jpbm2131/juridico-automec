using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Interfaces.BackEnd.Auth;

namespace Pnukee.ERP.Modulos.Identidades.Models.ResponseModels
{
    public class Sessao : IResponseModel
    {
        public Sessao(ISessao Sessao)
        {
            this.Token = Sessao.Token;
            this.Cliente = (Sessao.Cliente is null) ? null : new Cliente(Sessao.Cliente);
            this.SessaoID = Sessao.SessaoID;
            this.Operador = new Operador(Sessao.Operador);
            this.Permissoes = Sessao.Permissoes;
            this.Proibicoes = Sessao.Proibicoes;

            this.HomePage = "/";

            if (Sessao is DTOs.Sessao SEx)
            {
                this.HomePage = SEx.HomePage;
            }
        }


        public string Token { get; set; }
        public string SessaoID { get; set; }
        public Operador Operador { get; set; }
        public Cliente Cliente { get; set; }
        public string[] Permissoes { get; set; }
        public string[] Proibicoes { get; set; }
        public string HomePage { get; set; }
    }
}
