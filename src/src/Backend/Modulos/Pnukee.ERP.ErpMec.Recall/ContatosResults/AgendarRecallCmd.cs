using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.Data;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.ContatosResults
{
    internal class AgendarRecallCmd : ICommand
    {
        private readonly int _TelefoneID;
        private readonly ConvocacaoAgregada _Convocacao;
        private readonly DadosDeAgendamento _DadosDeAgendamento;
        private readonly RecallDSvc _Data;
        private readonly StatusManager _StatusManager;
        private readonly int _OperadorID;

        public AgendarRecallCmd(int TelefoneID, ConvocacaoAgregada Convocacao, DadosDeAgendamento DadosDeAgendamento, RecallDSvc Data, StatusManager StatusManager, int OperadorID)
        {
            _TelefoneID = TelefoneID;
            _Convocacao = Convocacao;
            _DadosDeAgendamento = DadosDeAgendamento;
            _Data = Data;
            _StatusManager = StatusManager;
            _OperadorID = OperadorID;

        }

        #region Implementation of ICommand

        public RetOk Execute()
        {


            var Agendamento = new Agendamento()
            {
                Data = DateTime.Now,
                DataAgendada = _DadosDeAgendamento.DataDeAgendamento,
                RefIDs =
                {
                    ConvocacaoID = _Convocacao.RegistroID,
                    OperadorID = _OperadorID
                }
            };


            using var Trans = _Data.Transacionar();

            var Telefone = ObterTelefone(_Convocacao, _TelefoneID);
            var RetTel = _StatusManager.AlterarStatusDoTelefone(Telefone, StatusDeTelefoneDeProprietario.PROPRIETARIO_CONTATADO, _OperadorID);
            if (!RetTel)
            {
                Trans.Cancelar();
                return RetTel;
            }

            var Ret = _Data.SalvarAgendamento(Agendamento);
            if (!Ret)
            {
                Trans.Cancelar();
                return Ret;
            }

            var RetStatus = _StatusManager.AlterarStatusDoAgendamento(Agendamento, StatusDeAgendamento.AGENDADO, _OperadorID);
            if (!RetStatus)
            {
                Trans.Cancelar();
                return RetStatus;
            }

            Trans.Confirmar();
            return new RetOk();
        }
        protected RegistroDeTelefone ObterTelefone(ConvocacaoAgregada Convocacao, int TelefoneID)
        {
            return Convocacao.Veiculo.Proprietarios.SelectMany(x => x.Contatos.Telefones).FirstOrDefault(x => x.RegistroID.Equals(TelefoneID));
        }

        #endregion
    }
}
