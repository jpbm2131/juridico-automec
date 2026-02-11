using Pnukee.ERP.ErpMec.Recall.AnalisadorDeLista;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.ErpMec.Recall.DTOs.Analises;
using Pnukee.ERP.ErpMec.Recall.Modulo;
using Pnukee.ERP.Interfaces.BackEnd.Apps;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.Aplicacao
{
    internal partial class RecallAPP : RecallAPPBase
    {
        private const string PASTA_STORAGE = "Recall";
        public RecallAPP(ISistema Sistema, RecallService Service) : base(Sistema, Service)
        {
        }

        public IOperadoresSource ObterOperadoresSource()
        {
            return Service;
        }

        public bool ChecarRecallExistePeloCodigo(string Codigo, int Cliente, int IgnorarParaID = 0)
        {
            return Service.ChecarRecallExistePeloCodigo(Codigo, Cliente, IgnorarParaID);
        }



        public DTOs.Recall ObterRecall(int RecallID)
        {
            using var BDCn = IniciarConexaoDeLote();

            var Recall = Service.ObterRecall(RecallID);
            if (Recall is null)
            {
                return null;
            }

            return Recall;
        }



        public RecallIdent ObterRecallIdent(int RecallID)
        {
            return Service.ObterRecallIdent(RecallID);
        }





        public AnaliseDeLista ObterAnaliseDeLista(RecallIdent Recall)
        {

            using var CN = IniciarConexaoDeLote();

            var Lista = Service.ObterListaDeRecallAgregada(Recall);
            var CidadesSelecionadas = Service.ObterCidadesAutorizadasDaLista(Lista.RegistroID);

            CN.Dispose();

            var Analyzer = new AnaliseDeListaBuilder(this.Service);

            return Analyzer.AnalizarLista(Lista, CidadesSelecionadas);

        }

        public PerfilDeOperador ObterPerfilDeOperador(int PerfilID)
        {

            return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ObterPerfilDeOperadoresPeloID(PerfilID, "Recall");

        }

        public RetOk AlterarPermissaoDoPerfil(PerfilDeOperador Perfil, string Permissao, bool Habilidada)
        {
            return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().AlterarPermissaoDoPerfil(Perfil, Permissao, Habilidada);

        }

        public RetOk AlterarPerfilDeOperador(PerfilDeOperador Perfil)
        {
            return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().AlterarPerfilDeOperador(Perfil);
        }

        public RetOk ExcluirPerfilDeOperador(PerfilDeOperador Perfil)
        {
            return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ExcluirPerfilDeOperador(Perfil);
        }

        public LicenciamentoOperadores ObterLicenciamentoDeOperadores(int ClienteID)
        {
            using var CN = IniciarConexaoDeLote();

            var Cfigs = Service.ObterConfigsDoCliente(ClienteID);

            var Opers = Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ObterOperadorsComPermissoesDoCliente(ClienteID);
            var Validos = Opers.Where(x => x.Permissoes.Any(y => y.Equals("recall-operador", StringComparison.OrdinalIgnoreCase)));
            Validos = Validos.Where(x => x.ClasseDeAcesso <= ClassesDeAcesso.NORMAL);

            return new LicenciamentoOperadores()
            {
                EmUso = Validos.Count(),
                Totais = Cfigs.LicOperadores
            };
        }

        public DefinicoesDeOperador[] ObterDefinicoesDeOperadoresDoModulo(int ClienteID)
        {
            return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ObterDefinicoesDeOperadores(ClienteID, "Recall");
        }

        public RetornoDeOperacao<DefinicoesDeOperador> CadastrarOperador(NovoOperador Operador)
        {
            var Permissoes = new ModuloSource().ObterListaDePermissoes();

            var Distintos = Operador.Permissoes.Except(Permissoes.Select(x => x.Permissao)).ToList();
            var DistintosProibicoes = Operador.Proibicoes.Except(Permissoes.Select(x => x.Permissao)).ToArray();

            if (DistintosProibicoes.Any()) Distintos.AddRange(DistintosProibicoes);

            Distintos = Distintos.Distinct().ToList();

            if (Distintos.Any())
            {
                if (Distintos.Count == 1)
                {
                    return new RetornoDeOperacao<DefinicoesDeOperador>(new ERPWStatusException(400, $"A permissão: '{Distintos[0]}' não é uma permissão válida do módulo."));
                }

                return new RetornoDeOperacao<DefinicoesDeOperador>(new ERPWStatusException(400, $"As permissões: '{string.Join(',', Distintos.ToArray())}' não são permissões válidas do módulo."));

            }

            if (!Operador.Permissoes.Any(x => x.Equals("recall-operador")))
            {
                var Ps = Operador.Permissoes.ToList();
                Ps.Insert(0, "recall-operador");
                Operador.Permissoes = Ps.ToArray();
            }

            Operador.HomePage = "/recall/";

            return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().CadastrarOperador(Operador);
        }

        public Associacao ObterAssociacaoDoOperador(int OperadorID, int ClienteID)
        {
            return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ObterAssociacaoDoOperadro(OperadorID, ClienteID);
        }

        public RetOk ValidarEmailDeUsername(string Email, int OperadorID)
        {
            return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ValidarUsername(Email, OperadorID);
        }

        public RetornoDeOperacao<DefinicoesDeOperador> SalvarOperador(int ClienteID, OperadorDeModulo DadosDeEdicao, DefinicoesDeOperador OperadorDefs)
        {
            var CurrentPermissoes = OperadorDefs.Operador.Permissoes.ToList();
            var CurrentProibicoes = OperadorDefs.Operador.Proibicoes.ToList();

            var PermissoesDoModulo = new ModuloSource().ObterListaDePermissoes();

            CurrentPermissoes.RemoveAll(x => PermissoesDoModulo.Any(y => y.Permissao.Equals(x, StringComparison.OrdinalIgnoreCase)));
            CurrentProibicoes.RemoveAll(x => PermissoesDoModulo.Any(y => y.Permissao.Equals(x, StringComparison.OrdinalIgnoreCase)));

            CurrentPermissoes.Add("recall-operador");
            CurrentPermissoes.AddRange(DadosDeEdicao.Permissoes);
            CurrentProibicoes.AddRange(DadosDeEdicao.Proibicoes);

            OperadorDefs.Operador.Permissoes = CurrentPermissoes.ToArray();
            OperadorDefs.Operador.Proibicoes = CurrentProibicoes.ToArray();

            OperadorDefs.Operador.Nome = DadosDeEdicao.Nome.PCase();
            OperadorDefs.OperadorInfo.Bloqueado = DadosDeEdicao.Bloqueado;

            var EmailRedefinido = !OperadorDefs.Email.Equals(DadosDeEdicao.Email, StringComparison.OrdinalIgnoreCase);
            return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().SalvarOperador(ClienteID, OperadorDefs.Operador, OperadorDefs.OperadorInfo.Bloqueado, DadosDeEdicao.Email, DadosDeEdicao.PerfilID, EmailRedefinido, "Recall");

        }



    }
}
