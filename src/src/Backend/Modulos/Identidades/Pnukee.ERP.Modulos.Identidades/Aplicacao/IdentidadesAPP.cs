using Pnukee.ERP.Core.BackEnd.Kernel;
using Pnukee.ERP.Core.BackEnd.Sistema;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.BackEnd.Apps;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.ERP.Modulos.Identidades.Builders;
using Pnukee.ERP.Modulos.Identidades.DTOs;
using Pnukee.Framework.Net.Cadastal.Contatos;

namespace Pnukee.ERP.Modulos.Identidades.Aplicacao
{
    public class IdentidadesAPP : AplicacaoBase, IIDentidadesApp
    {
        public IdentidadesSvc Service { get; }

        public IdentidadesAPP(Sistema Sistema) : base(Sistema)
        {
            this.Service = new IdentidadesSvc(Sistema);
        }

        #region Implementation of IIDentidadesApp

        internal RetornoDeOperacao<ISessao> CriarSessao(ICredenciais Credenciais)
        {
            var Builder = new CriarSessaoBuilder(this.Sistema, this.Service);
            Builder.IniciarAutenticacao(Credenciais);

            return Builder.GerarSessao();
        }

        public RetornoDeOperacao<bool> AssociarSessaoAoCliente(int OperadorID, int ClienteID)
        {
            throw new NotImplementedException();
        }

        public RetornoDeOperacao<ISessao> ObterSessaoPeloToken(string Token)
        {
            var TokenRet = Service.ParseToken(Sistema.Configs.Keys.MasterKey, Token);
            if (!TokenRet) return TokenRet.To<ISessao>();

            if (TokenRet.Retorno.Expiracao < DateTime.Now) return new RetornoDeOperacao<ISessao>(new ERPException("Token Expirado"));

            var Sessao = Service.ObterSessaoDoOperador(TokenRet.Retorno.OperadorID);
            if (Sessao is null)
            {
                return new RetornoDeOperacao<ISessao>(new ERPException("Sessão inexistente"));
            }

            if (!Sessao.SessaoID.Equals(TokenRet.Retorno.SessaoID))
            {
                return new RetornoDeOperacao<ISessao>(new ERPException("Sessão Invalida"));
            }

            return new RetornoDeOperacao<ISessao>(Sessao);
        }

        public void Logoff(ISessao Sessao)
        {
            Service.Logoff(Sessao);
        }

        public IOperador[] ObterOperadoresDoCliente(int ClienteID)
        {
            return Service.ObterOperadoresDoCliente(ClienteID);
        }

        public OperadorComPermissoes[] ObterOperadorsComPermissoesDoCliente(int ClienteID)
        {
            return Service.ObterOperadorsComPermissoesDoCliente(ClienteID);
        }

        public RetornoDeOperacao<PerfilDeOperador> CriarPerfilDeOperador(PerfilDeOperador Perfil)
        {
            return Service.SalvarPerfil(Perfil);
        }

        #endregion


        public PerfilDeOperador[] ObterPerfisDoCliente(int ClienteID, string Modulo = null)
        {

            List<PerfilDeOperador> Ret = new();

            var Permissoes = ObterTodasAsPermissoesDaAplicacao();

            Ret.Add(new(true)
            {
                ClienteID = ClienteID,
                Permissoes = Permissoes.Where(x => (Modulo is null) || x.Grupo.RemoverAcentos().Equals(Modulo.RemoverAcentos(), StringComparison.OrdinalIgnoreCase)).Select(x => x.Permissao).ToArray(),
                Nome = "Administrador"
            });


            var PerfisData = Service.ObterPerfisDoCliente(ClienteID, Modulo);

            if (PerfisData.Any())
            {
                Ret.AddRange(PerfisData);
            }

            return Ret.ToArray();
        }

        public PerfilDeOperador ObterPerfilDeOperadoresPeloID(int PerfilID, string Modulo = null)
        {
            return Service.ObterPerfilDeOperadoresPeloID(PerfilID, Modulo);
        }

        public RetOk AlterarPermissaoDoPerfil(PerfilDeOperador Perfil, string Permissao, bool Habilidada)
        {
            using var Trans = IniciarTransacao(Service);

            var Permissoes = AjustarPermissoes(Perfil.Permissoes, Permissao, Habilidada);

            Perfil.Permissoes = Permissoes.ToArray();

            var RetSalvar = Service.SalvarPerfil(Perfil);
            if (!RetSalvar)
            {
                Trans.Cancelar();
                Log.ToError(RetSalvar.Exception, $"Ocorreu um erro salvando a alteração do perfil.");
                return RetSalvar.ToRetOk();
            }

            var OperadoresDoPerfil = Service.ObterOperadoresDoPerfil(Perfil.RegistroID);
            foreach (var Operador in OperadoresDoPerfil)
            {
                Operador.Permissoes = AjustarPermissoes(Operador.Permissoes, Permissao, Habilidada);
                var RetOperador = Service.SalvarPermissoesDoOperador(Operador, Perfil.ClienteID);
                if (!RetOperador)
                {
                    Trans.Cancelar();
                    Log
                        .AddVar("Operador", Operador)
                        .AddVar("Permissões", Permissoes)
                        .ToError(RetOperador.Exception, $"Ocorreu um erro salvando a permissões do operador.");
                    return RetOperador;
                }
            }

            Trans.Confirmar();
            return new RetOk();
        }

        public RetOk AlterarPerfilDeOperador(PerfilDeOperador Perfil)
        {
            return Service.SalvarPerfil(Perfil).ToRetOk();
        }

        public RetOk ExcluirPerfilDeOperador(PerfilDeOperador Perfil)
        {

            return Service.ExcluirPerfilDeOperador(Perfil);

        }

        public DefinicoesDeOperador[] ObterDefinicoesDeOperadores(int ClienteID, string Modulo = null)
        {

            using var Cn = IniciarLoteConexao(Service);
            var Opers = ObterOperadorsComPermissoesDoCliente(ClienteID);

            if (!Modulo.IsNullOrEmpty())
            {
                //https://app.gitbook.com/o/Xyk59N8GD9sJnq3J5UpG/s/01kB1IzSn9Ci3FyiMVdt/convencoes/permissoes
                Opers = Opers.Where(x => x.Permissoes.Any(y => y.Equals(Modulo.ToLowerInvariant() + "-operador", StringComparison.OrdinalIgnoreCase))).ToArray();
            }

            if (Opers.Length == 0)
            {
                return Array.Empty<DefinicoesDeOperador>();
            }

            var IDs = Opers.Select(x => x.RegistroID).ToArray();

            var Infos = Service.ObterInformacoesDeOperadoresDosIDs(IDs);
            var Emails = Service.ObterEmailsDeOperadoresPelosIDs(IDs);
            var PerfilsMaps = Service.ObterPerfisAssociados(ClienteID, IDs, Modulo);
            var Perfis = Service.ObterPerfisDoCliente(ClienteID, Modulo);

            var Ret = new List<DefinicoesDeOperador>();
            foreach (var Operador in Opers)
            {
                Ret.Add(new DefinicoesDeOperador(
                    Operador,
                    Infos.FirstOrDefault(x => x.OperadorID.Equals(Operador.RegistroID)),
                    Emails.FirstOrDefault(x => x.Key.Equals(Operador.RegistroID)).Value,
                    Perfis.Select(x =>
                    {
                        var PMap = PerfilsMaps.FirstOrDefault(y => y.RefIDs.OperadorID.Equals(Operador.RegistroID));
                        if (PMap is null) return null;
                        var Perfil = Perfis.FirstOrDefault(z => z.RegistroID == PMap.RefIDs.PerfilID);
                        return new ObjetoNomeIndex(Perfil.RegistroID, Perfil.Nome);
                    }).FirstOrDefault())
                );
            }

            return Ret.ToArray();
        }

        public RetornoDeOperacao<DefinicoesDeOperador> CadastrarOperador(NovoOperador Operador)
        {

            using var CN = IniciarLoteConexao(Service);


            var ValidarUsername = Service.ConfirmarEmailUnico(Operador.Email);
            if (!ValidarUsername)
            {
                return new RetornoDeOperacao<DefinicoesDeOperador>(new ERPWStatusException(400, $"Já existe um operador no banco com o usernema/email: '{Operador.Email}'"));
            }

            using var Trans = IniciarTransacao(Service);

            var OperadorRet = Service.AdicionarOperador(Operador.Nome, Operador.Email, Operador.Email);
            if (!OperadorRet)
            {
                Trans.Cancelar();
                Log.AddVar("NovoOperador", Operador).Error(OperadorRet.Exception, "Erro salvando registros do operador.");
                return OperadorRet.To<DefinicoesDeOperador>();
            }

            var Info = new OperadorInfo()
            {
                Bloqueado = Operador.Bloqueado,
                DataCadastro = DateTime.Now,
                OperadorID = OperadorRet.Retorno.RegistroID
            };

            var OperadorInfoRet = Service.SalvarInfoDoOperador(Info);
            if (!OperadorInfoRet)
            {
                Trans.Cancelar();
                Log.AddVar("NovoOperador", Operador).Error(OperadorInfoRet.Exception, "Erro salvando registros de informações do operador.");
                return OperadorInfoRet.ToRetornoDeOperacaoException<DefinicoesDeOperador>();
            }

            var ClienteMapRet = Service.CriarAssociacao(Operador, OperadorRet.Retorno.RegistroID);
            if (!ClienteMapRet)
            {
                Trans.Cancelar();
                Log.AddVar("NovoOperador", Operador).Error(ClienteMapRet.Exception, "Erro salvando a associação do operador/cliente.");
                return ClienteMapRet.To<DefinicoesDeOperador>();
            }

            if (Operador.Perfil is not null)
            {
                var PerfilMapRet = Service.MapearPerfilParaOperador(OperadorRet.Retorno.RegistroID, Operador.Perfil.RegistroID);
                if (!PerfilMapRet)
                {
                    Trans.Cancelar();
                    Log.AddVar("NovoOperador", Operador).Error(PerfilMapRet.Exception, "Erro salvando a associação do operador/perfil.");
                    return PerfilMapRet.ToRetornoDeOperacaoException<DefinicoesDeOperador>();
                }
            }

            Trans.Confirmar();

            var OperComPermissoes = new OperadorComPermissoes()
            {
                ClasseDeAcesso = ClassesDeAcesso.NORMAL,
                Nome = Operador.Nome,
                Permissoes = Operador.Permissoes,
                Proibicoes = Operador.Proibicoes,
                RegistroID = OperadorRet.Retorno.RegistroID
            };

            return new RetornoDeOperacao<DefinicoesDeOperador>(new DefinicoesDeOperador(OperComPermissoes, Info, Operador.Email.ToLowerInvariant(), Operador.Perfil));

        }

        public Associacao ObterAssociacaoDoOperadro(int OperadorID, int ClienteID)
        {
            return Service.ObterAssociacoesDoOperador(OperadorID).FirstOrDefault(x => x.ClienteID.Equals(ClienteID));
        }

        private string[] AjustarPermissoes(string[] Permissoes, string Permissao, bool Habilidada)
        {

            var Ret = Permissoes?.ToList() ?? new List<string>();

            if (Habilidada)
            {
                Ret.Add(Permissao.ToLowerInvariant());
            } else
            {
                Ret.RemoveAll(x => x.Equals(Permissao, StringComparison.OrdinalIgnoreCase));
            }

            return Ret.Distinct().ToArray();
        }

        public PermissaoInfo[] ObterTodasAsPermissoesDaAplicacao()
        {

            var types = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(p => typeof(IPermissaoSource).IsAssignableFrom(p) && !(p.IsAbstract || p.IsInterface));

            var Instances = types.Select(Activator.CreateInstance);

            List<PermissaoInfo> Permissoes = new();

            foreach (IPermissaoSource instance in Instances)
            {
                Permissoes.AddRange(instance.ObterListaDePermissoes());
            }

            return Permissoes.ToArray();

        }

        public RetOk ValidarUsername(string Username, int IgnorarParaID)
        {
            if (!Email.Validar(Username))
            {
                return new RetOk(new ERPException("Não é um e-mail válido"));
            }

            return Service.ConfirmarEmailUnico(Username, IgnorarParaID) ? new RetOk() : new RetOk(new ERPException("O e-mail já está em uso por outro operador"));

        }

        public RetornoDeOperacao<DefinicoesDeOperador> SalvarOperador(int ClienteID, OperadorComPermissoes Operador, bool Bloqueado, string Email, int? PerfilID, bool EhEmailRedefinido, string Modulo)
        {

            using var Trans = IniciarTransacao(Service);


            var OperadorRet = Service.SalvarOperador(ClienteID, Operador, Email, EhEmailRedefinido);
            if (!OperadorRet)
            {
                Trans.Cancelar();
                Log.AddVar("Operador", Operador)
                    .AddVar("Email", Email)
                    .AddVar("ClienteID", ClienteID).Error(OperadorRet.Exception, "Erro salvando registros do operador.");
                return OperadorRet.ToRetornoDeOperacaoException<DefinicoesDeOperador>();
            }

            var Info = Service.ObterOperadorInfo(Operador.RegistroID);
            if (Info is null)
            {
                var Ex = new ERPException("Info de operador não localizada");
                Trans.Cancelar();
                Log.AddVar("Operador", Operador)
                    .ToError(Ex);

                return new RetornoDeOperacao<DefinicoesDeOperador>(Ex);
            }

            //Info.Bloqueado = Bloqueado;
            //var OperadorInfoRet = Service.SalvarInfoDoOperador(Info);
            //if (!OperadorInfoRet)
            //{
            //    Trans.Cancelar();
            //    Log.AddVar("Operador", Operador).Error(OperadorInfoRet.Exception, "Erro salvando registros de informações do operador.");
            //    return OperadorInfoRet.ToRetornoDeOperacaoException<DefinicoesDeOperador>();
            //}
            var Ass = Service.ObterAssociacoesDoOperador(Operador.RegistroID).FirstOrDefault(x => x.ClienteID == ClienteID);
            Ass.Bloqueado = Bloqueado;
            var RetAss = Service.SalvarAssociacao(Ass);
            if (!RetAss)
            {
                Trans.Cancelar();
                Log.AddVar("Operador", Operador)
                    .AddVar("Associacao", Ass).Error(RetAss.Exception, "Erro salvando a associação do cliente.");
                return RetAss.ToRetornoDeOperacaoException<DefinicoesDeOperador>();
            }

            var PermRet = Service.SalvarPermissoes(ClienteID, Operador);
            if (!PermRet)
            {
                Trans.Cancelar();
                Log.AddVar("Operador", Operador).Error(PermRet.Exception, "Erro salvando as permissões do operador.");
                return PermRet.ToRetornoDeOperacaoException<DefinicoesDeOperador>();
            }

            PerfilDeOperador Perfil = null; ;
            if (PerfilID > 0)
            {
                Perfil = Service.ObterPerfilDeOperadoresPeloID(PerfilID.Value, Modulo);
                if (Perfil is null || !Perfil.ClienteID.Equals(ClienteID))
                {
                    var MsgPerfil = (Perfil is null) ? "Perfil não localizado." : "O perfil não pertence ao cliente.";
                    var Ex = new ERPWStatusException(400, MsgPerfil);
                    Trans.Cancelar();
                    Log.AddVar("Operador", Operador)
                        .AddVar("PerfilID", PerfilID)
                        .ToError(Ex);


                    return new RetornoDeOperacao<DefinicoesDeOperador>(Ex);
                }
                var PerfilMapRet = Service.MapearPerfilParaOperador(Operador.RegistroID, PerfilID.Value);
                if (!PerfilMapRet)
                {
                    Trans.Cancelar();
                    Log.AddVar("Operador", Operador).Error(PerfilMapRet.Exception, "Erro salvando a associação do operador/perfil.");
                    return PerfilMapRet.ToRetornoDeOperacaoException<DefinicoesDeOperador>();
                }

            }

            Trans.Confirmar();
            return new RetornoDeOperacao<DefinicoesDeOperador>(new DefinicoesDeOperador(Operador, Info, Email.ToLowerInvariant(), Perfil));

        }

        public Associacao ObterAssociacaoDoOperador(int OperadorID, int ClienteID)
        {
            return Service.ObterAssociacoesDoOperador(OperadorID).FirstOrDefault(x => x.ClienteID.Equals(ClienteID));
        }

        public OperadorInfo ObterOperadorInfo(int OperadorID)
        {
            return Service.ObterOperadorInfo(OperadorID);
        }

        public ConexaoLote IniciarConexaoDeLote()
        {
            return this.IniciarLoteConexao(Service);
        }

        public RetOk DesconectarOperador(int OperadorID)
        {
            return Service.DesconectarOperador(OperadorID).Result;
        }

        public RetOk ResetarSenha(int OperadorID)
        {
            return Service.ResetarSenha(OperadorID);
        }

        public RetOk AlterarSenha(int OperadorID, string NovaSenha)
        {
            using var CN = IniciarConexaoDeLote();
            var Emails = Service.ObterEmailsDeOperadoresPelosIDs(new[] { OperadorID });

            if (Emails.Length == 0)
            {
                throw new InvalidOperationException("Não foi possível obter o e-mail do operador da sessão");
            }



            var HashSenha = PasswordHelper.PasswordHelper.GerarHashDeCredenciais(new Credenciais(Emails[0].Value, NovaSenha));
            if (HashSenha.IsNullOrEmpty())
            {
                return new RetOk(new ERPException("Não foi possível gerar o hash de senha das credenciais fornecidas"));
            }

            return Service.AlterarSenhaDoOperador(OperadorID, HashSenha);

        }
    }
}
