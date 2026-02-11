using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.Data;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.ContatosResults;

internal class RecallEfetuadoExternoCmd : ICommand
{
    private readonly int _TelefoneID;
    private readonly ConvocacaoAgregada _Convocacao;
    private readonly RecallDSvc _Data;
    private readonly StatusManager _StatusManager;
    private readonly int _OperadorID;
    private readonly DadosDeRecallExterno _DadosAdicionais;


    public RecallEfetuadoExternoCmd(int TelefoneID, ConvocacaoAgregada Convocacao, RecallDSvc Data, StatusManager StatusManager, int OperadorID, DadosDeRecallExterno DadosAdicionais)
    {
        _TelefoneID = TelefoneID;
        _Convocacao = Convocacao;
        _Data = Data;
        _StatusManager = StatusManager;
        _OperadorID = OperadorID;
        _DadosAdicionais = DadosAdicionais;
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
        var RetTelefone = _StatusManager.AlterarStatusDoTelefone(this.ObterTelefone(_Convocacao, _TelefoneID), StatusDeTelefoneDeProprietario.PROPRIETARIO_CONTATADO, _OperadorID, _DadosAdicionais.Descricao);
        if (!RetTelefone)
        {
            Trans.Cancelar();
            return RetTelefone;
        }

        var RetConv = _StatusManager.AlterarStatusDaConvocacao(_Convocacao, StatusDeConvocacao.JA_EFETUADA_EXTERNO, _OperadorID, $"O recall foi feito externamente em {_DadosAdicionais.Cidade.PCase()} na concessionária {_DadosAdicionais.Concessionaria.PCase()}");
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