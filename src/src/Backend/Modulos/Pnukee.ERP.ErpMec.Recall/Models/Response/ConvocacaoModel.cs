using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Auth;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response
{
    public class ConvocacaoModel : IResponseModel
    {
        public ConvocacaoModel(ConvocacaoAgregada Convocacao, OperadorProvider OperadorSource) : this(Convocacao.Recall, Convocacao.Veiculo, Convocacao.Agendamentos, Convocacao.Observacoes, OperadorSource)
        {
            this.Convocacao = new Convocacao(Convocacao, OperadorSource);
            this.ConvocacaoIniciada = true;

        }
        public ConvocacaoModel(DTOs.Recall Recall, DTOs.Veiculo Veiculo, DTOs.Agendamento[] Agendamentos, DTOs.ObservacaoDeConvocacao[] Observacoes, OperadorProvider OperadorSource)
        {
            this.Recall = new RecallOperacional(Recall);
            this.Veiculo = new Veiculo(Veiculo, OperadorSource);

            if (Agendamentos is not null)
            {
                this.Agendamentos = Agendamentos.Select(x => new Agendamento(x, OperadorSource)).ToArray();
            } else
            {
                this.Agendamentos = Array.Empty<Agendamento>();
            }

            if (Observacoes is not null)
            {
                this.Observacoes = Observacoes.Select(x => new ObservacaoDeConvocacao(x, OperadorSource)).ToArray();
            } else
            {
                this.Observacoes = Array.Empty<ObservacaoDeConvocacao>();
            }

        }

        public Veiculo Veiculo { get; set; }
        public RecallOperacional Recall { get; set; }

        public Convocacao Convocacao { get; set; }
        public bool ConvocacaoIniciada { get; }
        public Agendamento[] Agendamentos { get; set; }
        public ObservacaoDeConvocacao[] Observacoes { get; set; }
    }


}
