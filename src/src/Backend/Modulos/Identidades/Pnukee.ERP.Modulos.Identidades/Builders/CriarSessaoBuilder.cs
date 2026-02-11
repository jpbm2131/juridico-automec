using Pnukee.ERP.Core.BackEnd.Dados;
using Pnukee.ERP.Core.BackEnd.Sistema;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.ERP.Modulos.Identidades.Aplicacao;
using Pnukee.ERP.Modulos.Identidades.DTOs;
using Pnukee.ERP.Modulos.Identidades.PasswordHelper;
using Pnukee.Framework.Net.Data.BD;
using Sessao = Pnukee.ERP.Modulos.Identidades.DTOs.Sessao;

namespace Pnukee.ERP.Modulos.Identidades.Builders
{
    internal class CriarSessaoBuilder
    {

        private readonly IdentidadesSvc _IdentSvc;
        private BDConexaoControle _BDControle;

        private class InternalSkeleton
        {
            private string[] _Permissoes;
            private string[] _Proibicoes;

            public InternalSkeleton(ICredenciais credenciais)
            {
                Credenciais = credenciais;
            }

            public ICredenciais Credenciais { get; set; }
            public IOperador Operador { get; set; }
            public bool ProcessoSuspenso => this.UltimaException is not null;
            public Exception UltimaException { get; private set; }
            public IERPCliente Cliente { get; set; }
            public OperadorInfo OperadorInfo { get; set; }

            public string[] Permissoes
            {
                get => _Permissoes ?? Array.Empty<string>();
                set => _Permissoes = value;
            }
            public string[] Proibicoes
            {
                get => _Proibicoes ?? Array.Empty<string>();
                set => _Proibicoes = value;
            }

            public ClassesDeAcesso ClasseDeAcesso { get; set; }
            public string HomePage { get; set; }

            public void DefinirErro(Exception Exception)
            {
                this.UltimaException = Exception;
            }
        }

        public CriarSessaoBuilder(Sistema Sistema, IdentidadesSvc IdentSvc)
        {
            this.Sistema = Sistema;
            _IdentSvc = IdentSvc;
            InitConexaoDeLote();

        }

        private Sistema Sistema { get; }

        private InternalSkeleton Skeleton { get; set; }
        private IdentidadesSvc AuthSvc => _IdentSvc;

        internal void IniciarAutenticacao(ICredenciais Credenciais)
        {

            Skeleton = new InternalSkeleton(Credenciais);

            ObterOperador();
            ValidarCredenciais();
            CarregarInfoAdicionalDoOperador();
            ChecarBloqueioDeOperador();
            CarregarClienteDoOperador();

        }

        private void CarregarInfoAdicionalDoOperador()
        {
            if (Skeleton.ProcessoSuspenso) return;
            Skeleton.OperadorInfo = AuthSvc.ObterOperadorInfo(Skeleton.Operador.RegistroID);

        }

        private void CarregarClienteDoOperador()
        {
            if (Skeleton.ProcessoSuspenso) return;

            var Associacoes = AuthSvc.ObterAssociacoesDoOperador(Skeleton.Operador.RegistroID);
            if (Associacoes.SafeCount() == 0)
            {
                Skeleton.DefinirErro(new LoginException("Nenhum cliente associado ao operador", "Nenhuma conta está associada para login."));
                return;
            }

            var QuantAssociacoes = Associacoes.Length;
            Associacoes = Associacoes.Where(x => !x.Bloqueado).ToArray();
            if (Associacoes.Length == 0)
            {
                var ErroMsg = (QuantAssociacoes == 1) ? "Operador bloqueado" : "Não há contas com liberação de acesso para login";
                Skeleton.DefinirErro(new LoginException("Não há contas com acesso liberado para o operador", ErroMsg));
                return;
            }

            if (Associacoes.Length == 1)
            {
                Skeleton.Cliente = AuthSvc.ObterClientePeloID(Associacoes[0].ClienteID);
                Skeleton.Permissoes = Associacoes[0].Permissoes;
                Skeleton.Proibicoes = Associacoes[0].Proibicoes;
                Skeleton.ClasseDeAcesso = Associacoes[0].ClasseDeAcesso;
                Skeleton.HomePage = Associacoes[0].HomePage;
            }

        }

        private void ChecarBloqueioDeOperador()
        {

            if (Skeleton.ProcessoSuspenso) return;

            if (Skeleton.OperadorInfo.Bloqueado)
            {
                Skeleton.DefinirErro(new LoginException("Operador Bloqueado", "Operador bloqueado"));
            }

        }

        private void ValidarCredenciais()
        {
            if (Skeleton.ProcessoSuspenso) return;
            var HashDeSenha = AuthSvc.ObterHashDeSenhaDoOperador(Skeleton.Operador.RegistroID);

            var Result = PasswordHelper.PasswordHelper.ValidarHashDeCredenciais(HashDeSenha, Skeleton.Credenciais);
            if (Result == ValidacaoResults.INVALIDO)
            {
                Skeleton.DefinirErro(new LoginException("Senha incorreta", "Credenciais inválidas"));
            }

        }

        private void ObterOperador()
        {
            Skeleton.Operador = AuthSvc.ObterOperadorPeloUsername(Skeleton.Credenciais.Username);
            if (Skeleton.Operador is null)
            {
                Skeleton.DefinirErro(new LoginException($"Operador não localizado com o username '{Skeleton.Credenciais.Username}'", "Credenciais inválidas"));
            }

        }

        private void InitConexaoDeLote()
        {
            _BDControle?.Dispose();
            _BDControle = ((Conectores)Sistema.Conectores).BDConector.Conectar();

        }



        public RetornoDeOperacao<ISessao> GerarSessao()
        {

            if (Skeleton.ProcessoSuspenso)
            {
                var Ex = Skeleton.UltimaException;
                this.Dispose();
                return new RetornoDeOperacao<ISessao>(Ex);
            }

            var SessaoID = Guid.NewGuid();
            var Sessao = this.CriarSessao(
                SessaoID,
                this.GerarTokenDeSessao(SessaoID),
                Skeleton.Permissoes,
                Skeleton.Proibicoes,
                Skeleton.ClasseDeAcesso,
                ((Operador)Skeleton.Operador).RequerTrocaDeSenha,
                Skeleton.HomePage);

            var RetPersistencia = this.PersistirSessao(Sessao);
            if (!RetPersistencia)
            {
                return RetPersistencia.ToRetornoDeOperacaoException<ISessao>();
            }

            this.Dispose();
            return new RetornoDeOperacao<ISessao>(Sessao);

        }

        private string GerarTokenDeSessao(Guid SessaoID)
        {
            return AuthSvc.GerarTokenDeSessao(Sistema.Configs.Keys.MasterKey, SessaoID, Skeleton.Operador.RegistroID, Sistema.Configs.Gerais.TokenExpiracaoEmMinutos);
        }

        private RetOk PersistirSessao(Sessao Sessao)
        {
            return AuthSvc.PersistirSessao(Sessao, Sistema.Configs.Gerais.TempoDeSessaoEmMinutos);
        }

        private Sessao CriarSessao(Guid SessaoID, string Token, string[] Permissoes, string[] Proibicoes, ClassesDeAcesso ClasseDeAcesso, bool RequerTrocaDeSenha, string HomePage)
        {
            AuthSvc.RegistrarLogon(Skeleton.Operador.RegistroID);

            return new Sessao(
                Token,
                SessaoID,
                Skeleton.Operador,
                Skeleton.Cliente,
                Permissoes,
                Proibicoes,
                ClasseDeAcesso,
                RequerTrocaDeSenha,
                HomePage
            );



        }

        #region Implementation of IDisposable

        public void Dispose()
        {
            _BDControle?.Dispose();
            _BDControle = null;

            Skeleton = null;
        }

        #endregion
    }
}
