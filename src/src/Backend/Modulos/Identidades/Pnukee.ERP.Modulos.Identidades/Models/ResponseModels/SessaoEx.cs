using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Seguranca;

namespace Pnukee.ERP.Modulos.Identidades.Models.ResponseModels
{
    public class SessaoEx : Sessao
    {
        public SessaoEx(ISessao Sessao) : base(Sessao)
        {
            this.ClasseDeAcesso = new EnumInfo<ClassesDeAcesso>((int)Sessao.ClasseDeAcesso);
            this.RequerTrocaDeSenha = Sessao.RequerTrocaDeSenha;

        }

        public bool RequerTrocaDeSenha { get; set; }

        public EnumInfo<ClassesDeAcesso> ClasseDeAcesso { get; set; }
    }
}
