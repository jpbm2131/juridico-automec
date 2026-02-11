
using Mapster;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Juridico.DTOs
{
    public class Processo : ProcessoRef
    {
        private ProcIDs _ProcIDs;

        [AdaptIgnore]
        public NaturezaJuridica Natureza { get; set; }
        [AdaptIgnore]
        public ParteDeProcesso[] Partes { get; set; }
        [AdaptIgnore]
        public PedidoDeProcesso[] Pedidos { get; set; }
        [AdaptIgnore]
        public Unidade Unidade { get; set; }
        public Unidade Unidade2 { get; set; }
        public string Departamento { get; set; }
        public string FuncaoExercida { get; set; }
        public string Gerente { get; set; }
        public decimal ValorDaCausa { get; set; }
        public string Motivos { get; set; }
        public string Comarca { get; set; }
        public string Vara { get; set; }
        public string Andamento { get; set; }

        [AdaptIgnore]
        public Audiencia[] Audiencias { get; set; }
        [AdaptIgnore]
        public Probabilidade Probabilidade { get; set; }
        [AdaptIgnore]
        public ResultadoProcessual ResultadoProcessual { get; set; }
        [AdaptIgnore]
        public ArquivoInfo[] Arquivos { get; set; }
        [AdaptIgnore]
        public ProcIDs RefIDs => _ProcIDs;
        [AdaptIgnore]
        public Status Status { get; set; }
        [AdaptIgnore]
        public Tipo Tipo { get; set; }


        public struct ProcIDs
        {
            public int UnidadeID { get; set; }
            public int NaturezaID { get; set; }
            public int ProbabilidadeID { get; set; }
            public int ResultadoProcessualID { get; set; }
            public int Unidade2ID { get; set; }
            public int StatusID { get; set; }
            public int TipoID { get; set; }
        }

        public void SetRefIDs(ProcIDs ProcIDs)
        {
            this._ProcIDs = ProcIDs;
        }
    }
}
