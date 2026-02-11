using Pnukee.ERP.ErpMec.Recall.Aplicacao;
using Pnukee.ERP.ErpMec.Recall.ContatosResults;
using Pnukee.ERP.ErpMec.Recall.Data;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.Code
{
    internal class ResultadoDeContatoManager
    {
        private readonly RecallService _Service;
        private readonly ConvocacaoAgregada _Convocacao;
        private readonly StatusManager _StatusManager;

        private readonly RecallDSvc _Data;
        private readonly int _OperadorID;

        public ResultadoDeContatoManager(RecallService Service, ConvocacaoAgregada Convocacao, StatusManager StatusManager, RecallDSvc Data, int OperadorID)
        {
            _Service = Service;
            _Convocacao = Convocacao;
            _StatusManager = StatusManager;

            _Data = Data;
            _OperadorID = OperadorID;
        }

        public RetOk ProcessarResultadoDoContato(int TelefoneID, ParametrosDeContatoEfetuado Params)
        {

            using var Trans = _Data.ObterBDConector().IniciarTransacao();
            var Ret = new RetOk();

            switch (Params.TipoDeResultado)
            {
                case TiposDeResultadoDeContatoViaFone.INDEFINIDO:
                    break;
                case TiposDeResultadoDeContatoViaFone.INDICACAO_PROSSIVEL_PROPRIETARIO:
                    Ret = this.IndicarProprietario(TelefoneID, (IndicacaoDeContato)Params.Adicionais);
                    break;
                case TiposDeResultadoDeContatoViaFone.AGENDAMENTO:
                    Ret = this.AgendarRecall(TelefoneID, (DadosDeAgendamento)Params.Adicionais);
                    break;
                case TiposDeResultadoDeContatoViaFone.RETORNAR_LIGACAO:
                    Ret = this.RetornarLigacao(TelefoneID, (ObservacoesDeContato)Params.Adicionais);
                    break;
                case TiposDeResultadoDeContatoViaFone.RECALL_EFETUADO_INTERNO:
                    Ret = this.RecallEfetuadoInterno(TelefoneID, (ObservacoesDeContato)Params.Adicionais);
                    break;
                case TiposDeResultadoDeContatoViaFone.RECALL_EFETUADO_EXTERNO:
                    Ret = this.RecallEfetuadoExterno(TelefoneID, (DadosDeRecallExterno)Params.Adicionais);
                    break;
                case TiposDeResultadoDeContatoViaFone.SEM_INTERESSE_PROPRIETARIO:
                    Ret = this.SemInteresse(TelefoneID, (ObservacoesDeContato)Params.Adicionais);
                    break;
                case TiposDeResultadoDeContatoViaFone.VEICULO_FORA_CIRCULACAO:
                    Ret = this.VeiculoForaDeCirculacao(TelefoneID, (ObservacoesDeContato)Params.Adicionais);
                    break;
                case TiposDeResultadoDeContatoViaFone.TELEFONE_INVALIDO:
                    Ret = this.TelefoneInvalido(TelefoneID, (ObservacoesDeContato)Params.Adicionais);
                    break;
                case TiposDeResultadoDeContatoViaFone.SEM_CONTATO:
                    Ret = this.TelefoneSemContato(TelefoneID, (ObservacoesDeContato)Params.Adicionais);
                    break;
                case TiposDeResultadoDeContatoViaFone.DESCONHECE_PROPRIETARIO:
                case TiposDeResultadoDeContatoViaFone.NAO_PROPRIETARIO:
                    Ret = this.NaoEhProprietario(TelefoneID, (ObservacoesDeContato)Params.Adicionais);
                    break;
                default:
                    Trans.Cancelar();
                    throw new ArgumentOutOfRangeException(nameof(Params.TipoDeResultado), Params.TipoDeResultado, null);
            }

            if (!Ret)
            {
                Trans.Cancelar();
            } else
            {
                Trans.Confirmar();
            }

            return Ret;
        }

        private RetOk NaoEhProprietario(int TelefoneID, ObservacoesDeContato ParamsAdicionais)
        {
            var CMD = new NaoEhProprietarioCmd(TelefoneID, _Convocacao, _Service, _Data, _StatusManager, _OperadorID, ParamsAdicionais.Descricao);
            return CMD.Execute();
        }

        private RetOk TelefoneSemContato(int TelefoneID, ObservacoesDeContato ParamsAdicionais)
        {
            var CMD = new TelefoneSemContatoCmd(TelefoneID, _Convocacao, _Service, _Data, _StatusManager, _OperadorID, ParamsAdicionais.Descricao);
            return CMD.Execute();
        }

        private RetOk TelefoneInvalido(int TelefoneID, ObservacoesDeContato ParamsAdicionais)
        {
            var CMD = new TelefoneInvalidoCmd(TelefoneID, _Convocacao, _Service, _Data, _StatusManager, _OperadorID, ParamsAdicionais.Descricao);
            return CMD.Execute();
        }

        private RetOk VeiculoForaDeCirculacao(int TelefoneID, ObservacoesDeContato ParamsAdicionais)
        {
            var CMD = new VeiculoForaDeCirculacaoCmd(TelefoneID, _Convocacao, _Data, _StatusManager, _OperadorID, ParamsAdicionais.Descricao);
            return CMD.Execute();
        }

        private RetOk SemInteresse(int TelefoneID, ObservacoesDeContato ParamsAdicionais)
        {
            var CMD = new SemInteresseCmd(TelefoneID, _Convocacao, _Data, _StatusManager, _OperadorID, ParamsAdicionais.Descricao);
            return CMD.Execute();

        }

        private RetOk RecallEfetuadoExterno(int TelefoneID, DadosDeRecallExterno ParamsAdicionais)
        {
            var CMD = new RecallEfetuadoExternoCmd(TelefoneID, _Convocacao, _Data, _StatusManager, _OperadorID, ParamsAdicionais);
            return CMD.Execute();
        }

        private RetOk RecallEfetuadoInterno(int TelefoneID, ObservacoesDeContato ParamsAdicionais)
        {
            var CMD = new RecallEfetuadoInternoCmd(TelefoneID, _Convocacao, _Data, _StatusManager, _OperadorID, ParamsAdicionais.Descricao);
            return CMD.Execute();
        }

        private bool ObterTelefonesParaContatar(RegistroDeTelefone Tel)
        {
            switch (Tel.Status)
            {
                case StatusDeTelefoneDeProprietario.LISTADO:
                case StatusDeTelefoneDeProprietario.INDICADO:
                case StatusDeTelefoneDeProprietario.RETORNAR:
                    return true;
                case StatusDeTelefoneDeProprietario.PROPRIETARIO_CONTATADO:
                case StatusDeTelefoneDeProprietario.DESCARTADO:
                case StatusDeTelefoneDeProprietario.INVALIDO:
                    return false;
                default:
                    throw new ArgumentOutOfRangeException();
            }

        }

        private RetOk RetornarLigacao(int TelefoneID, ObservacoesDeContato Observacoes)
        {

            return _StatusManager.AlterarStatusDoTelefone(this.ObterTelefone(TelefoneID), StatusDeTelefoneDeProprietario.RETORNAR, _OperadorID, Observacoes.Descricao);

        }

        private RegistroDeTelefone ObterTelefone(int TelefoneID)
        {
            return _Convocacao.Veiculo.Proprietarios.SelectMany(x => x.Contatos.Telefones).FirstOrDefault(x => x.RegistroID.Equals(TelefoneID));
        }

        private RetOk AgendarRecall(int TelefoneID, DadosDeAgendamento DadosDeAgendamento)
        {

            var CMD = new AgendarRecallCmd(TelefoneID, _Convocacao, DadosDeAgendamento, _Data, _StatusManager, _OperadorID);
            return CMD.Execute();


        }

        private RetOk IndicarProprietario(int TelefoneID, IndicacaoDeContato Indicacao)
        {

            var CMD = new IndicarTelefoneCmd(TelefoneID, _Convocacao, Indicacao, _Data, _StatusManager, _OperadorID);
            return CMD.Execute();

        }

    }
}
