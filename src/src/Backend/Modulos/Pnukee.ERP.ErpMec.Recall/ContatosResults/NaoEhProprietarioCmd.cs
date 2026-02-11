using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.Aplicacao;
using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.Data;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Serilog;

namespace Pnukee.ERP.ErpMec.Recall.ContatosResults;

internal class NaoEhProprietarioCmd : ICommand
{
    private readonly int _TelefoneID;
    private readonly ConvocacaoAgregada _Convocacao;
    private readonly RecallService _Service;
    private readonly RecallDSvc _Data;
    private readonly StatusManager _StatusManager;
    private readonly int _OperadorID;
    private readonly string _Observacoes;

    public NaoEhProprietarioCmd(int TelefoneID, ConvocacaoAgregada Convocacao, RecallService Service, RecallDSvc Data, StatusManager StatusManager, int OperadorID, string Observacoes)
    {
        _TelefoneID = TelefoneID;
        _Convocacao = Convocacao;
        _Service = Service;
        _Data = Data;
        _StatusManager = StatusManager;
        _OperadorID = OperadorID;
        _Observacoes = Observacoes;
        this.Log = Service.Sistema.ObterLogManager().CriarLogger("NaoEhProprietarioCmd");
    }

    private ILogger Log { get; set; }

    #region Overrides of CommandBase

    public RetOk Execute()
    {

        //! Alterar o Status do Telefone Inválido
        //! Alterar Status da Convocacão
        //! -> Alterar Status do Veiculo
        //! ->-> Alterar status dos proprietários
        //! ->->-> Alterar Status dos telefones dos proprietários para ignorados

        using var Trans = _Data.Transacionar();

        //! Alterar o Status do Telefone Confirmado
        var RetTelefone = _StatusManager.AlterarStatusDoTelefone(this.ObterTelefone(_Convocacao, _TelefoneID), StatusDeTelefoneDeProprietario.NAO_PROPRIETARIO, _OperadorID, _Observacoes);
        if (!RetTelefone)
        {
            Trans.Cancelar();
            return RetTelefone;
        }

        //! Atualiza o proprietário
        if (!ContemTelefoneParaTentativa() && !_Convocacao.Veiculo.ProprietarioAtualizado)
        {
            var Ret = _Service.AtualizarProprietario(_Convocacao);
            if (!Ret)
            {
                Log.AddVar("VeiculoID", _Convocacao.Veiculo.RegistroID)
                    .AddVar("ConvocacaoID", _Convocacao.RegistroID)
                    .ToError($"Ocorreu um erro atualizando o proprietário do veiculo #{_Convocacao.Veiculo.RegistroID:Veiculo}");

                var RetConv = _StatusManager.AlterarStatusDaConvocacao(_Convocacao, StatusDeConvocacao.NAO_CONCLUSIVEL, _OperadorID, _Observacoes);
                if (!RetConv)
                {
                    Trans.Cancelar();
                    return RetTelefone;
                }
            }

            if (Ret.Retorno.SemDadosDePesquisa)
            {
                var RetConv = _StatusManager.AlterarStatusDaConvocacao(_Convocacao, StatusDeConvocacao.NAO_CONCLUSIVEL, _OperadorID, _Observacoes);
                if (!RetConv)
                {
                    Trans.Cancelar();
                    return RetTelefone;
                }

                _Convocacao.DataFim = DateTime.Now;
                var RetDtFim = _Data.SalvarCovocacao(_Convocacao);
                if (!RetDtFim)
                {
                    Trans.Cancelar();
                    return RetDtFim;
                }
            } else
            {

                var CurrentProp = _Convocacao.Veiculo.Proprietarios.FirstOrDefault(x => x.RegistroID.Equals(this.ObterTelefone(_Convocacao, _TelefoneID).RefIDs.ProprietarioID));
                var TelefonesValidos = CurrentProp.Contatos.Telefones.Where(x => x.Pendente).ToArray();
                if (TelefonesValidos.SafeCount() == 0)
                {
                    var RetCurProp = _StatusManager.AlterarStatusDeProprietario(CurrentProp, StatusDeProprietario.NAO_LOCALIZADO, _TelefoneID);
                    if (!RetCurProp)
                    {
                        Log.AddVar("ConvocacaoID", _Convocacao.RegistroID)
                            .ToError($"Ocorreu um erro atualizando o status do proprietário #{CurrentProp.RegistroID:ProprietarioID} do veiculo #{_Convocacao.Veiculo.RegistroID:VeiculoID}");
                        Trans.Cancelar();
                        return RetCurProp;
                    }

                }
            }


        } else
        {
            if (!ContemTelefoneParaTentativa() && _Convocacao.Veiculo.ProprietarioAtualizado)
            {
                var RetConv = _StatusManager.AlterarStatusDaConvocacao(_Convocacao, StatusDeConvocacao.NAO_CONCLUSIVEL, _OperadorID, _Observacoes);
                if (!RetConv)
                {
                    Trans.Cancelar();
                    return RetTelefone;
                }

                _Convocacao.DataFim = DateTime.Now;
                var RetDtFim = _Data.SalvarCovocacao(_Convocacao);
                if (!RetDtFim)
                {
                    Trans.Cancelar();
                    return RetDtFim;
                }

            }
        }

        Trans.Confirmar();
        return new RetOk();

    }

    private bool ContemTelefoneParaTentativa()
    {
        return _Convocacao.Veiculo.Proprietarios.SelectMany(x => x.Contatos.Telefones).Any(x => x.Pendente);

    }

    protected RegistroDeTelefone ObterTelefone(ConvocacaoAgregada Convocacao, int TelefoneID)
    {
        return Convocacao.Veiculo.Proprietarios.SelectMany(x => x.Contatos.Telefones).FirstOrDefault(x => x.RegistroID.Equals(TelefoneID));
    }

    #endregion
}