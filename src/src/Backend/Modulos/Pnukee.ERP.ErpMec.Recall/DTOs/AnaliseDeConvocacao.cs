namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    internal class AnaliseDeConvocacao
    {
        public Recall Recall { get; set; }
        public Veiculo[] Veiculos { get; set; }
        public Convocacao[] Convocacoes { get; set; }
        public InformacoesDeAgendamento[] Agendamentos { get; set; }
    }
}
