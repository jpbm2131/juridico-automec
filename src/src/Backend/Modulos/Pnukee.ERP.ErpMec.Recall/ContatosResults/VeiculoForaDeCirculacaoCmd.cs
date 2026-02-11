using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.Data;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.ContatosResults;

internal class VeiculoForaDeCirculacaoCmd : ICommand
{
    private readonly int _TelefoneID;
    private readonly ConvocacaoAgregada _Convocacao;
    private readonly RecallDSvc _Data;
    private readonly StatusManager _StatusManager;
    private readonly int _OperadorID;
    private readonly string _Observacoes;

    public VeiculoForaDeCirculacaoCmd(int TelefoneID, ConvocacaoAgregada Convocacao, RecallDSvc Data, StatusManager StatusManager, int OperadorID, string Observacoes)
    {
        _TelefoneID = TelefoneID;
        _Convocacao = Convocacao;
        _Data = Data;
        _StatusManager = StatusManager;
        _OperadorID = OperadorID;
        _Observacoes = Observacoes;
    }
    #region Overrides of CommandBase

    public RetOk Execute()
    {

        //! Alterar o Status do Telefone Confirmado
        //! Alterar Status da Convocacão
        //! -> Alterar Status do Veiculo
        //! ->-> Alterar status dos proprietários
        //! ->->-> Alterar Status dos telefones dos proprietários para ignorados

        using var Trans = _Data.Transacionar();

        //! Alterar o Status do Telefone Confirmado
        var RetTelefone = _StatusManager.AlterarStatusDoTelefone(this.ObterTelefone(_Convocacao, _TelefoneID), StatusDeTelefoneDeProprietario.PROPRIETARIO_CONTATADO, _OperadorID, _Observacoes);
        if (!RetTelefone)
        {
            Trans.Cancelar();
            return RetTelefone;
        }

        var RetConv = _StatusManager.AlterarStatusDaConvocacao(_Convocacao, StatusDeConvocacao.VEICULO_FORA_CIRCULACAO, _OperadorID, _Observacoes);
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

        Trans.Confirmar();
        return new RetOk();
    }

    #endregion

    protected RegistroDeTelefone ObterTelefone(ConvocacaoAgregada Convocacao, int TelefoneID)
    {
        return Convocacao.Veiculo.Proprietarios.SelectMany(x => x.Contatos.Telefones).FirstOrDefault(x => x.RegistroID.Equals(TelefoneID));
    }
}