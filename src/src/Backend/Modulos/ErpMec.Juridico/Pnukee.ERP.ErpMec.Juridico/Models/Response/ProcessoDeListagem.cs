using Mapster;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.ErpMec.Juridico.Code;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response
{
    public class ProcessoDeListagem : IResponseModel
    {

        public ProcessoDeListagem(DTOs.ProcessoDeListagem Processo,
            IOperadoresSource OperadoresSource,
            IObjetoFactory<TiposObjetosJuridicos> ObjetoFactory)
        {
            Partes = Processo.Partes.Select(x => new ParteDeProcesso(x)).ToArray();

            if (Processo.RefIDs.NaturezaID > 0) this.Natureza = new NaturezaJuridica(ObjetoFactory.ObterObjeto<DTOs.NaturezaJuridica>(TiposObjetosJuridicos.NATUREZA_JURIDICA, Processo.RefIDs.NaturezaID));
            if (Processo.RefIDs.UnidadeID > 0) this.Unidade = new Unidade(ObjetoFactory.ObterObjeto<DTOs.Unidade>(TiposObjetosJuridicos.UNIDADE, Processo.RefIDs.UnidadeID));
            if (Processo.RefIDs.ProbabilidadeID > 0) this.Probabilidade = new Probabilidade(ObjetoFactory.ObterObjeto<DTOs.Probabilidade>(TiposObjetosJuridicos.PROBABILIDADE, Processo.RefIDs.ProbabilidadeID));
            if (Processo.RefIDs.ResultadoProcessualID > 0) this.ResultadoProcessual = new ResultadoProcessual(ObjetoFactory.ObterObjeto<DTOs.ResultadoProcessual>(TiposObjetosJuridicos.RESULTADO_PROCESSUAL, Processo.RefIDs.ResultadoProcessualID));

            Processo.Adapt(this);
        }

        public int RegistroID { get; set; }
        public int ClienteID { get; set; }
        public string Numero { get; set; }
        public string Comarca { get; set; }
        public decimal ValorDaCausa { get; set; }
        [AdaptIgnore]
        public NaturezaJuridica Natureza { get; set; }
        [AdaptIgnore]
        public ParteDeProcesso[] Partes { get; set; }
        [AdaptIgnore]
        public PedidoDeProcesso[] Pedidos { get; set; }
        [AdaptIgnore]
        public Unidade Unidade { get; set; }
        public Audiencia[] Audiencias { get; set; }
        [AdaptIgnore]
        public Probabilidade Probabilidade { get; set; }
        [AdaptIgnore]
        public ResultadoProcessual ResultadoProcessual { get; set; }

    }
}
