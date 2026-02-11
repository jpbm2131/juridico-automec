using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Juridico.DTOs
{
    public class ProcessoDeListagem : ObjetoIndexado, IObjetoDeCliente
    {
        private ProcIDs _ProcIDs;
        public int ClienteID { get; set; }
        public string Numero { get; set; }
        public string Comarca { get; set; }
        public decimal ValorDaCausa { get; set; }

        public ProcIDs RefIDs => _ProcIDs;
        public ParteDeProcesso[] Partes { get; set; }

        public struct ProcIDs
        {
            public int UnidadeID { get; set; }
            public int NaturezaID { get; set; }
            public int ProbabilidadeID { get; set; }
            public int ResultadoProcessualID { get; set; }

        }

        public void SetRefIDs(ProcIDs ProcIDs)
        {
            this._ProcIDs = ProcIDs;
        }

    }
}
