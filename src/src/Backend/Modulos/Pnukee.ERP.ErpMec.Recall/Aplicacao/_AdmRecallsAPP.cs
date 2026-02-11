using Microsoft.AspNetCore.Http;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.ErpMec.Recall.ProcessadorDeLista;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Notificacoes;
using Pnukee.ERP.Notificacoes.Notificadores;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Locais;

namespace Pnukee.ERP.ErpMec.Recall.Aplicacao
{
    internal delegate RetornoDeOperacao<RegistroDeArquivo> SalvarArquivoDelegate(RecallIdent Recall, IFormFile Arquivo, int OperadorID);
    internal partial class RecallAPP
    {

        public DTOs.Recall[] ObterRecallsDoCliente(int ClienteID)
        {

            return Service.ObterRecallsDoCliente(ClienteID);


        }
        public RetornoDeOperacao<DTOs.Recall> AtualizarRecall(DTOs.Recall RecallAtual, DTOs.Recall RecallAlterado)
        {

            RecallAtual.Codigo = RecallAlterado.Codigo;
            RecallAtual.DataInformativo = RecallAlterado.DataInformativo;
            RecallAtual.Motivo = RecallAlterado.Motivo;
            RecallAtual.Valor = RecallAlterado.Valor;
            RecallAtual.Bonus = RecallAlterado.Bonus;
            RecallAtual.Observacoes = RecallAlterado.Observacoes;
            RecallAtual.InstrucoesTecnicasHtml = RecallAlterado.InstrucoesTecnicasHtml;
            RecallAtual.InstrucoesConvocacaoHtml = RecallAlterado.InstrucoesConvocacaoHtml;
            RecallAtual.Ativo = RecallAlterado.Ativo;

            RecallAtual.ArquivosCodes = RecallAlterado.ArquivosCodes;

            using var Trans = IniciarTransacao(Service);
            var RetSave = Service.SalvarRecall(RecallAtual, RecallAtual.ArquivosCodes);

            if (!RetSave)
            {
                Trans.Cancelar();
                Log.AddVar("Recall", RecallAtual).ToError(RetSave.Exception, $"Erro Salvando os dados do processo no banco.");
                return RetSave;
            }

            Trans.Confirmar();
            return new RetornoDeOperacao<DTOs.Recall>(RecallAtual);

        }

        public StatusDeListaDeRecall ObterStatusDaListaDeRecall(RecallIdent Recall)
        {
            return Service.ObterStatusDaListaDeRecall(Recall);
        }
        public RetornoDeOperacao<DTOs.Recall> CriarNovoRecall(ISessao Sessao, DTOs.Recall Recall, string[] ArquivosCodes)
        {
            using var CN = IniciarLoteConexao(Service);

            if (Recall.RegistroID == 0)
            {
                var Ret = Service.SalvarRecall(Recall, ArquivosCodes);
                if (!Ret)
                {
                    Log.ToError(Ret.Exception, $"Erro Criando o Recall");
                    return Ret;
                }

                //Ret.Retorno.Arquivos = Service.ObterArquivosDoRecall(Ret.Retorno.RegistroID);

                Sistema.Notificador
                    .AdicionarNotificacao(new NTFLink(
                        new NTFDestinos().AddClienteGrupo("Recall", Sessao.Cliente.RegistroID),
                        "Novo Recall",
                        $"O Recall {Recall.Codigo} foi cadastrado.",
                        $"/recall/recall/{Recall.RegistroID}")
                    {
                        OperadorOrigemID = Sessao.Operador.RegistroID
                    })
                    .EnviarNotificacoes();

            } else
            {
                throw new InvalidOperationException("Este método só pode ser chamado para novos arquivos");
            }

            CN.Dispose();

            return new RetornoDeOperacao<DTOs.Recall>(Recall);
        }

        public RetornoDeOperacao<ListaDeRecall> CriarListaDeRecall(RecallIdent Recall, IFormFile Arquivo, int OperadorID)
        {
            var RetLista = Service.RegistrarListaDoRecall(Recall, Arquivo, OperadorID, this.SalvarArquivo);
            if (!RetLista)
            {
                return RetLista;
            }

            var Processador = new ProcessadorDeLista.ProcessadorDeLista(Sistema.IniciarLogger("Processador De Lista"));
            var ListaRet = Processador.Parsear(Arquivo.OpenReadStream());
            if (!ListaRet)
            {
                Service.InvalidarLista(RetLista.Retorno);
                Log.ToError(ListaRet.Exception, $"Ocorreu um erro parseando a lista do arquivo informado.");
                return ListaRet.To<ListaDeRecall>();
            }

            var ListaRetMontagem = MontarLista(RetLista.Retorno, ListaRet.Retorno);
            if (!ListaRetMontagem)
            {
                Service.InvalidarLista(RetLista.Retorno);
                Log.ToError(ListaRetMontagem.Exception, $"Ocorreu um erro montando a lista do arquivo informado.");
                return ListaRetMontagem.To<ListaDeRecall>();
            }

            var Lista = ListaRetMontagem.Retorno;
            using var Trans = IniciarTransacao(Service);

            var RetPersistencia = Service.SalvarVeiculosDaLista(Recall, Lista, OperadorID);
            if (!RetPersistencia)
            {
                Trans.Cancelar();
                Service.InvalidarLista(RetLista.Retorno);
                Log.ToError(RetPersistencia.Exception, $"Ocorreu um erro ao salvar os veículos de lista.");
                return RetPersistencia.ToRetornoDeOperacaoException<ListaDeRecall>();
            }

            var StatusMgr = new StatusManager(Service, Sistema.ObterLogManager());
            StatusMgr.AlterarStatusDaLista(Lista, StatusDeListaDeRecall.GERADA);

            Trans.Confirmar();

            return new RetornoDeOperacao<ListaDeRecall>(Lista);
        }


        private RetornoDeOperacao<ListaDeRecallAgregada> MontarLista(ListaDeRecall Lista, ListaItem[] ListaArquivoItems)
        {
            var Veiculos = new List<Veiculo>();
            ListaItem CurListaItem = null;
            try
            {
                foreach (var ListaItem in ListaArquivoItems)
                {
                    CurListaItem = ListaItem;
                    var VeiculoSource = ListaItem.Veiculo;
                    var V = new Veiculo()
                    {
                        Chassi = VeiculoSource.Chassi,
                        Marca = VeiculoSource.Marca.PCase(),
                        Modelo = VeiculoSource.Modelo,
                        Placa = VeiculoSource.Placa?.ToUpperInvariant(),
                        Status = StatusDeVeiculo.LISTADO
                    };


                    if (ListaItem.Proprietario is null)
                    {
                        Veiculos.Add(V);
                        continue;
                    }

                    var PropSource = ListaItem.Proprietario;
                    var P = new Proprietario()
                    {
                        DataCadastro = DateTime.Now,
                        Nome = PropSource.Nome.PCase(),
                        UDoc = PropSource.UDoc
                    };

                    P.Contatos = new Contatos
                    {
                        Emails = PropSource.Contatos.Emails.Select(x => new RegistroDeEmail(x)).ToArray(),
                        Telefones = PropSource.Contatos.Telefones.Select(x => new RegistroDeTelefone(x)).ToArray()
                    };

                    var PropEnd = PropSource.Endereco;
                    if (PropEnd is not null && PropEnd.Valido)
                    {
                        var End = new EnderecoDeProprietario()
                        {
                            Bairro = PropEnd.Bairro?.PCase(),
                            CEP = PropEnd.CEP,
                            Cidade = PropEnd.Cidade?.PCase(),
                            Endereco = PropEnd.Endereco?.PCase(),
                            UF = PropEnd.UF.ToUpperInvariant(),
                        };

                        P.Enderecos = new[] { End };
                    }

                    V.Proprietarios = new[] { P };
                    Veiculos.Add(V);

                }
            } catch (Exception e)
            {
                Log.AddVar("Lista Item", CurListaItem).Error(e, "Ocorreu um erro no processo de montagem da lista.");
                return new RetornoDeOperacao<ListaDeRecallAgregada>(e);
            }


            var ListaRet = new ListaDeRecallAgregada();
            ListaRet.Assign(Lista);
            ListaRet.Veiculos = Veiculos.ToArray();

            return new RetornoDeOperacao<ListaDeRecallAgregada>(ListaRet);
        }
        public RetOk AutorizarConvocacaoDaCidade(RecallIdent Recall, UF UF, string Cidade, int OperadorID)
        {

            using var CN = IniciarConexaoDeLote();

            var Lista = Service.ObterListaDeRecallAgregada(Recall);
            if (Lista is null ||
                Lista.Status is
                    StatusDeListaDeRecall.INDEFINIDA or
                    StatusDeListaDeRecall.CRIANDO)
            {
                return new RetOk(new ERPWStatusException(404, "Não há lista processada para este recall", true));
            }

            CN.Dispose();

            var Veiculos = Lista.Veiculos.Where(x =>
                    x.Status == StatusDeVeiculo.LISTADO &&
                    x.UF is not null &&
                    x.UF.Sigla.Equals(UF.Sigla) &&
                    x.ObterCidade().Equals(Cidade))
                .ToArray();



            using var Trans = IniciarTransacao(Service);

            var RetAutoriz = Service.SalvarAutorizacaoDaCidade(Lista, UF, Cidade, OperadorID);
            if (!RetAutoriz)
            {
                Trans.Cancelar();
                Log.AddVar("RecallID", Recall.RegistroID)
                    .AddVar("ListaID", Lista.RegistroID)
                    .AddVar("Cidade", Cidade)
                    .AddVar("UF", UF.Sigla).ToError(RetAutoriz.Exception, $"Não foi possível salvar a autorização de convocação.");
                return RetAutoriz;
            }
            var StatusManager = new StatusManager(Service, Sistema.ObterLogManager());
            StatusManager.AlterarStatusDosVeiculos(Veiculos, StatusDeVeiculo.PENDENTE_CONVOCACAO, OperadorID);

            Trans.Confirmar();

            return new RetOk();

        }

        public ExtratoDeConsultas ObterExtratoDeConsulta(int ClienteID)
        {

            using var CN = IniciarConexaoDeLote();

            var TransacoesDeConsultas = Service.ObterTransacoesDeConsultas(ClienteID);
            var TransacoesPagamentos = Service.ObterTransacoesDePgtosDeConsultas(ClienteID);

            CN.Dispose();


            return new ExtratoDeConsultas(TransacoesDeConsultas.Concat(TransacoesPagamentos).ToArray());
        }
    }
}
