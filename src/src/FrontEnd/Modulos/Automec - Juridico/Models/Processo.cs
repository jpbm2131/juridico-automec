namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.Models
{
    public class Processo
    {
        public int RegistroID { get; set; }
        public int ClienteID { get; set; }
        public string Numero { get; set; }
        public NaturezaJuridica Natureza { get; set; }
        public ParteDeProcesso[] Partes { get; set; }
        public PedidoDeProcesso[] Pedidos { get; set; }
        public Unidade Unidade { get; set; }
        public Unidade Unidade2 { get; set; }
        public string Departamento { get; set; }
        public string FuncaoExercida { get; set; }
        public string Gerente { get; set; }
        public decimal ValorDaCausa { get; set; }
        public string Motivos { get; set; }
        public string Comarca { get; set; }
        public string Vara { get; set; }
        public Audiencia[] Audiencias { get; set; }
        public Probabilidade Probabilidade { get; set; }
        public ResultadoProcessual ResultadoProcessual { get; set; }
        public Arquivo[] Arquivos { get; set; }
        public TipoProcessual Tipo { get; set; }
        public StatusProcessual Status { get; set; }
        public string Andamento { get; set; }
    }
}
