using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.ERP.Web.Models.Identidades;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Models.Acesso
{
    public class Sessao : ISessao, IPermissoesManager
    {
        public Sessao()
        {
            this.Invalida = false;
        }

        public Operador Operador { get; set; }
        public string Token { get; set; }
        public Cliente Cliente { get; set; }
        public ClassesDeAcesso ClasseDeAcesso { get; set; }
        public string[] Permissoes { get; set; }
        public string[] Proibicoes { get; set; }
        public bool RequerTrocaDeSenha { get; set; }
        public string HomePage { get; set; }
        public bool Invalida { get; private set; }

        public bool ChecarProibicao(string[] Permissoes)
        {
            if (Permissoes.SafeCount() == 0)
            {
                return false;
            }

            if (this.Proibicoes.SafeCount() == 0)
            {
                return false;
            }

            return Permissoes.Any(ChecarProibicao);
        }

        public bool ChecarProibicao(string Permissao)
        {
            if (Permissao.IsNullOrEmpty())
            {
                return false;
            }

            if (this.Proibicoes.SafeCount() == 0)
            {
                return false;
            }

            return this.Proibicoes.Select(x => x.ToUpperInvariant()).Contains(Permissao.ToUpperInvariant());

        }

        public bool ChecarPermissao(string[] Permissoes)
        {
            if (this.ChecarProibicao(Permissoes))
            {
                return false;
            }

            if (this.Permissoes.SafeCount() == 0)
            {
                return false;
            }

            if (Permissoes.SafeCount() == 0)
            {
                return false;
            }

            return Permissoes.Any(ChecarPermissao);
        }


        public bool ChecarPermissao(string Permissao)
        {
            if (this.ChecarProibicao(Permissao))
            {
                return false;
            }

            if (this.Permissoes.SafeCount() == 0)
            {
                return false;
            }

            return this.Permissoes.Select(x => x.ToUpperInvariant()).Contains(Permissao.ToUpperInvariant());

        }

        public static Sessao Vazia()
        {
            return new Sessao()
            {
                Invalida = true
            };
        }
    }
}
