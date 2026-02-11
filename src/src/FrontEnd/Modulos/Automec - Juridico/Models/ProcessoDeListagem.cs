namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.Models
{
    public class ProcessoDeListagem
    {
        public int RegistroID { get; set; }
        public int ClienteID { get; set; }
        public string Numero { get; set; }
        public NaturezaJuridica Natureza { get; set; }
        public ParteDeProcesso[] Partes { get; set; }
        public PedidoDeProcesso[] Pedidos { get; set; }
        public Unidade Unidade { get; set; }
        public decimal ValorDaCausa { get; set; }
        public string Comarca { get; set; }
        public Audiencia[] Audiencias { get; set; }
        public Probabilidade Probabilidade { get; set; }
        public ResultadoProcessual ResultadoProcessual { get; set; }
    }
}
