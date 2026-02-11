using Newtonsoft.Json.Linq;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Seguranca;

namespace Pnukee.ERP.Modulos.Identidades.DTOs
{
    public class Sessao : ISessao
    {
        private Sessao()
        {

        }
        public Sessao(string Token, Guid SessaoID, IOperador Operador, IERPCliente Cliente, string[] Permissoes, string[] Proibicoes, ClassesDeAcesso ClassesDeAcesso, bool RequerTrocaDeSenha, string HomePage)
        {
            this.Token = Token;
            this.SessaoID = SessaoID.ToString();
            this.Operador = Operador;
            this.Cliente = Cliente;
            this.Permissoes = Permissoes;
            this.Proibicoes = Proibicoes;
            this.ClasseDeAcesso = ClassesDeAcesso;
            this.RequerTrocaDeSenha = RequerTrocaDeSenha;
            this.HomePage = HomePage;
        }

        public bool RequerTrocaDeSenha { get; set; }


        public string Token { get; private init; }
        public string SessaoID { get; private init; }
        public IOperador Operador { get; private set; }
        public IERPCliente Cliente { get; private set; }
        public ClassesDeAcesso ClasseDeAcesso { get; private init; }
        public string[] Permissoes { get; private set; }
        public string[] Proibicoes { get; private set; }
        public string HomePage { get; private set; }

        public static Sessao Restore(string JSessao)
        {
            try
            {
                var J = JObject.Parse(JSessao);

                var Ret = new Sessao()
                {
                    Token = J.Value<string>("Token"),
                    SessaoID = J.Value<string>("SessaoID"),
                    RequerTrocaDeSenha = J.Value<bool>("RequerTrocaDeSenha"),
                    ClasseDeAcesso = (ClassesDeAcesso)J.Value<int>("ClasseDeAcesso"),
                    HomePage = J.Value<string>("HomePage") ?? "/"
                };

                Ret.Operador = J["Operador"]!.ToObject<Operador>();
                Ret.Cliente = J["Cliente"]?.ToObject<Cliente>();
                Ret.Permissoes = J["Permissoes"]?.ToObject<string[]>();
                Ret.Proibicoes = J["Proibicoes"]?.ToObject<string[]>();

                return Ret;

            } catch
            {
                return null;
            }

        }
    }
}
