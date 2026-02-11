using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.Data;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.ContatosResults
{
    internal class IndicarTelefoneCmd : ICommand
    {
        private readonly int _TelefoneID;
        private readonly ConvocacaoAgregada _Convocacao;
        private readonly IndicacaoDeContato _Indicacao;
        private readonly RecallDSvc _Data;
        private readonly StatusManager _StatusManager;
        private readonly int _OperadorID;

        public IndicarTelefoneCmd(int TelefoneID, ConvocacaoAgregada Convocacao, IndicacaoDeContato Indicacao, RecallDSvc Data, StatusManager StatusManager, int OperadorID)
        {
            _TelefoneID = TelefoneID;
            _Convocacao = Convocacao;
            _Indicacao = Indicacao;
            _Data = Data;
            _StatusManager = StatusManager;
            _OperadorID = OperadorID;

        }

        #region Overrides of CommandBase

        public RetOk Execute()
        {

            var AllProps = _Convocacao.Veiculo.Proprietarios;
            var Fones = AllProps.Select(x => x.Contatos.Telefones);

            if (Fones.Any(x => x.Equals(_Indicacao.Telefone)))
            {
                return new RetOk(new ERPException("O telefone já foi adicionado à convocação", ErrorCodes.INDICACAO_TEL_DUPLICADO, true));
            }

            var Props = AllProps.Where(x => !StatusFinalizado(x.Status));
            var CurProp = Props.FirstOrDefault(x => x.Status == StatusDeProprietario.PROCURANDO);

            if (VerificarSeTelEhDoProperietarioAtual(CurProp))
            {
                return AdicionarTelefoneAoPropAtual(CurProp);
            } else
            {
                return CriarNovoProprietario();
            }



        }

        private RetOk CriarNovoProprietario()
        {

            using var Trans = _Data.Transacionar();

            var NovoProp = new Proprietario()
            {
                RefIDs =
                {
                    VeiculoID = _Convocacao.Veiculo.RegistroID
                },
                DataCadastro = DateTime.Now,
                Nome = _Indicacao.Nome.PCase(),
            };

            var RetProp = _Data.SalvarProprietario(NovoProp);
            if (!RetProp)
            {
                Trans.Cancelar();
                return RetProp;
            }

            var Tel = new RegistroDeTelefone(_Indicacao.Telefone)
            {
                RefIDs = { ProprietarioID = NovoProp.RegistroID }
            };

            var RetTel = _Data.SalvarTelefone(Tel);
            if (!RetTel)
            {
                Trans.Cancelar();
                return RetTel;
            }

            NovoProp.Contatos = new Contatos
            {
                Telefones = new[] { Tel }
            };


            var RetStatus1 = _StatusManager.AlterarStatusDeProprietario(NovoProp, StatusDeProprietario.INDICADO, _OperadorID);
            if (!RetStatus1)
            {
                Trans.Cancelar();
                return RetStatus1;
            }

            var CurTel = _Convocacao.Veiculo.Proprietarios.Select(x => x.Contatos.Telefones).FirstOrDefault(x => x.Any(y => y.RegistroID.Equals(_TelefoneID))).FirstOrDefault(x => x.RegistroID.Equals(_TelefoneID));
            var RetStatus2 = _StatusManager.AlterarStatusDoTelefone(CurTel, StatusDeTelefoneDeProprietario.INVALIDO, _OperadorID);
            if (!RetStatus2)
            {
                Trans.Cancelar();
                return RetStatus2;
            }

            Trans.Confirmar();
            return new RetOk();


        }

        private bool VerificarSeTelEhDoProperietarioAtual(Proprietario CurProp)
        {

            return CurProp is not null && (_Indicacao.Nome.IsNullOrEmpty() || _Indicacao.Nome.Equals(CurProp.Nome, StringComparison.OrdinalIgnoreCase));

        }

        private RetOk AdicionarTelefoneAoPropAtual(Proprietario CurProp)
        {
            using var Trans = _Data.Transacionar();

            var Reg = new RegistroDeTelefone(_Indicacao.Telefone)
            {
                RefIDs =
                {
                    ProprietarioID = CurProp.RegistroID
                }
            };
            var Ret = _Data.SalvarTelefone(Reg);
            if (!Ret)
            {
                return Ret;
            }

            var RetStatus = _StatusManager.AlterarStatusDoTelefone(Reg, StatusDeTelefoneDeProprietario.INDICADO, _OperadorID);
            if (!RetStatus)
            {
                return RetStatus;
            }

            var CurTel = _Convocacao.Veiculo.Proprietarios.Select(x => x.Contatos.Telefones).FirstOrDefault(x => x.Any(y => y.RegistroID.Equals(_TelefoneID))).FirstOrDefault(x => x.RegistroID.Equals(_TelefoneID));
            var RetStatus2 = _StatusManager.AlterarStatusDoTelefone(CurTel, StatusDeTelefoneDeProprietario.INVALIDO, _OperadorID);
            if (!RetStatus2)
            {
                Trans.Cancelar();
                return RetStatus2;
            }

            Trans.Confirmar();
            return new RetOk();

        }

        #endregion


        private bool StatusFinalizado(StatusDeProprietario Status)
        {
            switch (Status)
            {
                case StatusDeProprietario.LISTADO:
                case StatusDeProprietario.PROCURANDO:
                case StatusDeProprietario.INDICADO:
                case StatusDeProprietario.ATUALIZADO:
                    return false;
                case StatusDeProprietario.DESCARTADO:
                case StatusDeProprietario.CONFIRMADO:
                case StatusDeProprietario.NAO_LOCALIZADO:
                case StatusDeProprietario.BUSCA_AUTORIZADA:
                    return true;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Status), Status, null);
            }
        }
    }
}
