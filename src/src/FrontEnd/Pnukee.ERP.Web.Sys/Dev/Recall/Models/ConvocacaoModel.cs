using System;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Models
{
    public class ConvocacaoModel
    {
        public Veiculo Veiculo { get; set; }
        public RecallOperacional Recall { get; set; }

        public Convocacao Convocacao { get; set; }

        public Agendamento[] Agendamentos { get; set; }

        public bool ConvocacaoIniciada { get; set; }

        public bool ConvocacaoConcluida
        {
            get
            {
                if (Convocacao is null) return false;
                switch (Convocacao.Status)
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

        public ObservacaoDeConvocacao[] Observacoes { get; set; }
    }
}
