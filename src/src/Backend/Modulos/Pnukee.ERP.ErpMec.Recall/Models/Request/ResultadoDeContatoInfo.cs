using Newtonsoft.Json;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.Atributos;
using Pnukee.ERP.Interfaces.Exceptions;

namespace Pnukee.ERP.ErpMec.Recall.Models.Request
{
    public class ResultadoDeContatoInfo
    {
        [RequeridoNonZero]
        public TiposDeResultadoDeContatoViaFone TipoDeResultado { get; set; }
        public object DadosAdicionais { get; set; }

        internal ParametrosDeContatoEfetuado ToDTO()
        {
            object Params = null;

            switch (this.TipoDeResultado)
            {
                case TiposDeResultadoDeContatoViaFone.INDEFINIDO:
                    Params = new ERPException("Parâmetro 'TipoDeResultado' não suportado");
                    break;
                case TiposDeResultadoDeContatoViaFone.INDICACAO_PROSSIVEL_PROPRIETARIO:
                    Params = this.DadosAdicionais.EnsureObjeto().To(ExtrairIndicacao);
                    break;
                case TiposDeResultadoDeContatoViaFone.AGENDAMENTO:
                    Params = this.DadosAdicionais.EnsureObjeto().To(ExtrairDataAgendamento);
                    break;
                case TiposDeResultadoDeContatoViaFone.RECALL_EFETUADO_EXTERNO:
                    Params = this.DadosAdicionais.EnsureObjeto().To(ExtrairServicoExterno);
                    break;
                case TiposDeResultadoDeContatoViaFone.RECALL_EFETUADO_INTERNO:
                case TiposDeResultadoDeContatoViaFone.RETORNAR_LIGACAO:
                case TiposDeResultadoDeContatoViaFone.SEM_INTERESSE_PROPRIETARIO:
                case TiposDeResultadoDeContatoViaFone.VEICULO_FORA_CIRCULACAO:
                case TiposDeResultadoDeContatoViaFone.TELEFONE_INVALIDO:
                case TiposDeResultadoDeContatoViaFone.SEM_CONTATO:
                case TiposDeResultadoDeContatoViaFone.DESCONHECE_PROPRIETARIO:
                    Params = this.DadosAdicionais.EnsureObjeto().To(ExtrairDadosAdicionais);
                    break;
                case TiposDeResultadoDeContatoViaFone.NAO_PROPRIETARIO:
                    Params = this.DadosAdicionais.To(ExtrairDadosAdicionais);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return new ParametrosDeContatoEfetuado()
            {
                TipoDeResultado = this.TipoDeResultado,
                Adicionais = Params
            };
        }

        private DadosDeRecallExterno ExtrairServicoExterno()
        {
            try
            {
                return JsonConvert.DeserializeObject<DadosDeRecallExterno>(this.DadosAdicionais.ToString());
            } catch (Exception)
            {
                return new DadosDeRecallExterno();
            }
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

        private IndicacaoDeContato ExtrairIndicacao()
        {
            try
            {
                return JsonConvert.DeserializeObject<IndicacaoDeContato>(this.DadosAdicionais.ToString());
            } catch (Exception)
            {
                return new IndicacaoDeContato();
            }
        }
    }

    static class LocalExtensions
    {
        public static object EnsureObjeto(this object Instancia)
        {
            return Instancia ?? new ERPException("O parâmetro 'DadosAdicionais' é requerido");
        }
        public static object To<T>(this object Instancia, Func<T> Converter)
        {
            if (Instancia is ERPException) return Instancia;

            try
            {
                return Converter();
            } catch (Exception e)
            {
                return new ERPException("O parâmetro 'DadosAdicionais' é inválido", e);
            }

        }
    }
}
