using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.Data.Factoryes;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.Aplicacao
{
    internal partial class RecallService
    {
        public RecallParaConvocacao[] ObterRecallsParaOperacao(int ClienteID)
        {
            return Data.ObterRecallsParaOperacao(ClienteID);
        }

        public Veiculo[] ObterVeiculosDeOperacao(RecallIdent Recall)
        {
            var IDs = Data.ObterIDsDeVeiculosParaOperacao(Recall.RegistroID);

            var Fact = new VeiculosFactory(this.Data, new ProprietariosFactory(this.Data));
            return Fact.ConstruirVeiculos(IDs);
        }

        public ConvocacaoAgregada ObterConvocacaoDoVeiculo(Veiculo Veiculo)
        {

            var Fact = new ConvocacaoFactory(Data, new VeiculosFactory(this.Data, new ProprietariosFactory(this.Data)));
            return Fact.ConstruirConvocacaoDoVeiculo(Veiculo);

        }

        public RetOk SalvarConvocacao(Convocacao Convocacao)
        {
            return Data.SalvarCovocacao(Convocacao);
        }

        public RetOk ProcessarResultadoDoContato(ConvocacaoAgregada Convocacao, int TelefoneID, int OperadorID, ParametrosDeContatoEfetuado Params)
        {
            using var Trans = IniciaTransacao();

            var Manager = new ResultadoDeContatoManager(this, Convocacao, new StatusManager(this, Sistema.ObterLogManager()), Data, OperadorID);
            var Ret = Manager.ProcessarResultadoDoContato(TelefoneID, Params);
            if (!Ret)
            {
                Trans.Cancelar();
                return Ret;
            }

            Trans.Confirmar();
            return new RetOk();
        }

        public RetOk RegistrarBillingsDePesquisa(Billing[] Billings)
        {
            return Data.RegistrarBillingsDePesquisa(Billings);
        }

        public RetOk MarcarAtualizacaoDeProprietarioDoVeiculo(Veiculo Veiculo, bool ConsultaGerouResultados)
        {

            using var Trans = IniciaTransacao();

            var StatusManager = new StatusManager(this, Sistema.ObterLogManager());
            var RetStatus = StatusManager.AlterarStatusDoVeiculo(Veiculo, ConsultaGerouResultados ? StatusDeVeiculo.PROP_ATUALIZADO : StatusDeVeiculo.PROP_ATUALIZADO_NULL, 0);
            if (!RetStatus)
            {
                Trans.Cancelar();
                return RetStatus;
            }

            Veiculo.ProprietarioAtualizado = true;
            var Ret = Data.SetarVeiculoPesquisado(Veiculo.RegistroID);
            if (!Ret)
            {
                Trans.Cancelar();
            } else
            {
                Trans.Confirmar();
            }

            return Ret;

        }

        public RetOk SalvarAgendamentoInfo(AgendamentoInfo AgendamentoInfo)
        {
            return Data.SalvarAgendamentoInfo(AgendamentoInfo);
        }

        public RetOk AdicionarObservacao(ObservacaoDeConvocacao Obs)
        {
            return Data.AdicionarObservacao(Obs);
        }

        public Convocacao[] ObterConvocacoesDosVeiculos(int[] VeiculosIDs)
        {
            return Data.ObterConvocacoesDosVeiculos(VeiculosIDs);
        }

        public InformacoesDeAgendamento[] ObterAgendamentosDoRecall(int RecallID)
        {
            return Data.ObterAgendamentosDoRecall(RecallID);
        }


        public RetOk Reagendar(ConvocacaoAgregada Convocacao, int AgendamentoID, int OperadorID, ParametrosDeCancelamentoDeAgendamento Params)
        {

            var StatusManager = new StatusManager(this, Sistema.IniciarLogger(string.Empty));

            using var Trans = IniciaTransacao();

            var Agendamento = Convocacao.Agendamentos.FirstOrDefault(x => x.RegistroID.Equals(AgendamentoID));

            var RetStatus1 = StatusManager.AlterarStatusDoAgendamento(Agendamento, StatusDeAgendamento.CANCELADO, OperadorID);
            if (!RetStatus1)
            {
                Trans.Cancelar();
                return RetStatus1;
            }

            var NovoAgendamento = new Agendamento()
            {
                Data = DateTime.Now,
                DataAgendada = ((DadosDeAgendamento)Params.Adicionais).DataDeAgendamento,
                RefIDs =
                {
                    ConvocacaoID = Convocacao.RegistroID,
                    OperadorID = OperadorID
                }
            };


            var Ret = Data.SalvarAgendamento(NovoAgendamento);
            if (!Ret)
            {
                Trans.Cancelar();
                return Ret;
            }

            var RetStatus = StatusManager.AlterarStatusDoAgendamento(NovoAgendamento, StatusDeAgendamento.AGENDADO, OperadorID);
            if (!RetStatus)
            {
                Trans.Cancelar();
                return RetStatus;
            }

            Trans.Confirmar();
            return new RetOk();

        }

        public RetOk CancelarAgendamento(ConvocacaoAgregada Convocacao, int AgendamentoID, int OperadorID, ParametrosDeCancelamentoDeAgendamento Params)
        {
            var StatusManager = new StatusManager(this, Sistema.IniciarLogger(string.Empty));

            using var Trans = IniciaTransacao();

            var Agendamento = Convocacao.Agendamentos.FirstOrDefault(x => x.RegistroID.Equals(AgendamentoID));

            var RetStatus1 = StatusManager.AlterarStatusDoAgendamento(Agendamento, StatusDeAgendamento.CANCELADO, OperadorID);
            if (!RetStatus1)
            {
                Trans.Cancelar();
                return RetStatus1;
            }

            Convocacao.DataFim = DateTime.Now;
            var RetSalvaConv = Data.SalvarCovocacao(Convocacao);
            if (!RetSalvaConv)
            {
                Trans.Cancelar();
                return RetSalvaConv;
            }

            var Ret = StatusManager.AlterarStatusDaConvocacao(Convocacao, StatusDeConvocacao.SEM_INTERESSE, OperadorID, ((ObservacoesDeContato)Params.Adicionais).Descricao);
            if (!Ret)
            {
                Trans.Cancelar();
                return Ret;
            }

            Trans.Confirmar();
            return new RetOk();
        }
    }
}
