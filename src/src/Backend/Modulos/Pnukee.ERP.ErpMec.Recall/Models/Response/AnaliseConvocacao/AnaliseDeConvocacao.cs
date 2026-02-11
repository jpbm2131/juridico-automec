using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response
{
    public class AnaliseDeConvocacao : IResponseModel
    {
        internal AnaliseDeConvocacao(DTOs.AnaliseDeConvocacao Analise, OperadorProvider OperadorSource)
        {

            var GrupoStatus = Analise.Convocacoes.Agrupar(x => x.Status);

            GruposDeConvocacoes = GrupoStatus.Select(x => new GrupoDeConvocacao(x.Key, x.Value, Analise.Veiculos, Analise.Agendamentos, OperadorSource)).ToArray();
            Recall = new AnaliseDeConvocacao_Recall(Analise.Recall);

            var VeiculosComConvocacao = GruposDeConvocacoes.SelectMany(x => x.Convocacoes.Select(y => y.Veiculo)).ToArray();

            var VeiculosSemConvocacaoArr = Analise.Veiculos.Where(x => VeiculosComConvocacao.All(y => y.RegistroID != x.RegistroID));

            this.VeiculosSemConvocacao = VeiculosSemConvocacaoArr.Select(x => new VeiculoDeGrupo(x)).ToArray();

        }

        public VeiculoDeGrupo[] VeiculosSemConvocacao { get; set; }

        public AnaliseDeConvocacao_Recall Recall { get; set; }
        public GrupoDeConvocacao[] GruposDeConvocacoes { get; set; }

    }

    public class GrupoDeConvocacao
    {
        public GrupoDeConvocacao(StatusDeConvocacao Status, DTOs.Convocacao[] TodasAsConvocacao, DTOs.Veiculo[] TodosOsVeiculos, InformacoesDeAgendamento[] Agendamentos, OperadorProvider OperadorProvider)
        {
            this.Status = new EnumInfo<StatusDeConvocacao>((int)Status);
            this.Convocacoes = TodasAsConvocacao.Where(x => x.Status.Equals(Status)).Select(x => new ConvocacaoDeGrupo(x, TodosOsVeiculos, Agendamentos, OperadorProvider)).ToArray();
        }

        public EnumInfo<StatusDeConvocacao> Status { get; set; }
        public ConvocacaoDeGrupo[] Convocacoes { get; set; }
    }

    public class ConvocacaoDeGrupo
    {
        public ConvocacaoDeGrupo(DTOs.Convocacao Convocacao, DTOs.Veiculo[] TodosOsVeiculos, InformacoesDeAgendamento[] Agendamentos, OperadorProvider OperadorProvider)
        {
            this.Veiculo = new VeiculoDeGrupo(TodosOsVeiculos.FirstOrDefault(x => x.RegistroID.Equals(Convocacao.RefIDs.VeiculoID)));
            if (Convocacao.RefIDs.OperadorID > 0)
            {
                this.Operador = new NomeIndex(OperadorProvider.ObterOperador(Convocacao.RefIDs.OperadorID));
            }

            this.DataInicio = Convocacao.DataInicio;
            this.DataFim = Convocacao.DataFim.isNullDate() ? null : Convocacao.DataFim.ToISO();

            Agendamentos = Agendamentos.OrderByDescending(x => x.DataAgendamento).ToArray();

            if (Convocacao.Status == StatusDeConvocacao.AGENDADA)
            {
                var Agendamento = Agendamentos.FirstOrDefault(x => x.RefIDs.ConvocacaoID.Equals(Convocacao.RegistroID));
                this.DataAgendamento = Agendamento.DataAgendamento.ToISO();
            }

        }

        public string DataFim { get; set; }
        public DateTime DataInicio { get; set; }
        public NomeIndex Operador { get; set; }
        public string DataAgendamento { get; set; }


        public VeiculoDeGrupo Veiculo { get; set; }
    }
}
