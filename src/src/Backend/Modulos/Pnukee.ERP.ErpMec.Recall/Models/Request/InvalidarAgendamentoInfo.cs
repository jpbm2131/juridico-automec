using Newtonsoft.Json;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.Atributos;
using Pnukee.ERP.Interfaces.Exceptions;

namespace Pnukee.ERP.ErpMec.Recall.Models.Request;

public class InvalidarAgendamentoInfo
{
    [RequeridoNonZero]
    public TiposInvalidacaoDeAgendamento TipoDeInvalidacao { get; set; }
    public object DadosAdicionais { get; set; }

    internal ParametrosDeCancelamentoDeAgendamento ToDTO()
    {
        object Params = null;
        switch (this.TipoDeInvalidacao)
        {
            case TiposInvalidacaoDeAgendamento.INDEFINIDO:
                Params = new ERPException("Parâmetro 'TipoDeInvalidacao' não suportado");
                break;
            case TiposInvalidacaoDeAgendamento.REAGENDAMENTO:
                Params = this.DadosAdicionais.EnsureObjeto().To(ExtrairDataAgendamento);
                break;
            case TiposInvalidacaoDeAgendamento.CANCELAMENTO:
                Params = this.DadosAdicionais.EnsureObjeto().To(ExtrairDadosAdicionais);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        return new ParametrosDeCancelamentoDeAgendamento()
        {
            TipoDeInvalidacao = this.TipoDeInvalidacao,
            Adicionais = Params
        };
    }

    private ObservacoesDeContato ExtrairDadosAdicionais()
    {
        try
        {
            return JsonConvert.DeserializeObject<ObservacoesDeContato>(this.DadosAdicionais.ToString());
        } catch (Exception)
        {
            return new ObservacoesDeContato();
        }
    }

    private DadosDeAgendamento ExtrairDataAgendamento()
    {
        try
        {
            return JsonConvert.DeserializeObject<DadosDeAgendamento>(this.DadosAdicionais.ToString());
        } catch (Exception)
        {
            return new DadosDeAgendamento();
        }

    }

}