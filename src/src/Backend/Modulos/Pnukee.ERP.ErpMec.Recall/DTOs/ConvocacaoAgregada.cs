namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    public class ConvocacaoAgregada : Convocacao, ILogSource
    {
        public ConvocacaoAgregada() : base()
        {
        }


        public Recall Recall { get; set; }
        public Veiculo Veiculo { get; set; }
        public Agendamento[] Agendamentos { get; set; }

        #region Implementation of ILogSource

        public RegistroDeLog[] Logs { get; set; }
        public ObservacaoDeConvocacao[] Observacoes { get; set; }

        #endregion
    }
}
