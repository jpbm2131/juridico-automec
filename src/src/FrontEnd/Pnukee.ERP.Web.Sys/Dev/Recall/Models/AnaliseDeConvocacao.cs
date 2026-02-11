using System;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Models
{
    public class AnaliseDeConvocacao
    {
        public RecallInfo Recall { get; set; }
        public GruposDeConvocacoes[] GruposDeConvocacoes { get; set; }
        public VeiculoDeGrupo[] VeiculosSemConvocacao { get; set; }

        public class RecallInfo
        {
            public int RegistroID { get; set; }
            public string Codigo { get; set; }
            public string Motivo { get; set; }
            public DateTime DataCadastro { get; set; }
        }



    }
    public class GruposDeConvocacoes
    {
        public StatusDeConvocacao Status { get; set; }
        public ConvocacaoDeGrupo[] Convocacoes { get; set; }

        public bool StatusDeConclusao
        {
            get
            {
                switch (this.Status)
                {
                    case StatusDeConvocacao.CONVOCACAO_NAO_LOCALIZADA:
                    case StatusDeConvocacao.NAO_INICIADO:
                    case StatusDeConvocacao.BUSCANDO_CONTATO:
                    case StatusDeConvocacao.AGENDADA:
                        return false;
                    case StatusDeConvocacao.NAO_CONCLUSIVEL:
                    case StatusDeConvocacao.JA_EFETUADA_INTERNO:
                    case StatusDeConvocacao.JA_EFETUADA_EXTERNO:
                    case StatusDeConvocacao.SEM_INTERESSE:
                    case StatusDeConvocacao.VEICULO_FORA_CIRCULACAO:
                    case StatusDeConvocacao.RECALL_EFETUADO:
                        return true;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
    }


    public class ConvocacaoDeGrupo
    {
        public DateTime? DataFim { get; set; }
        public DateTime DataInicio { get; set; }
        public ObjetoNomeIndex Operador { get; set; }
        public VeiculoDeGrupo Veiculo { get; set; }
        public DateTime? DataAgendamento { get; set; }
    }

    public class VeiculoDeGrupo
    {
        public int RegistroID { get; set; }
        public string Chassi { get; set; }
        public string Modelo { get; set; }
        public string Cidade { get; set; }
        public string UF { get; set; }
    }
}
