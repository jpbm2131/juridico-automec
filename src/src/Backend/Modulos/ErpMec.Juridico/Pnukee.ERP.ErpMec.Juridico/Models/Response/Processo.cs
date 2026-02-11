using Mapster;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.ErpMec.Juridico.Code;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response
{
    public class Processo : IResponseModel
    {
        public Processo(DTOs.Processo Processo,
            IOperadoresSource OperadoresSource)
        {

            Processo.Adapt(this);


            if (Processo.Arquivos.SafeCount() > 0)
            {
                this.Arquivos = Processo.Arquivos.Select(x => new Arquivo(x, OperadoresSource)).ToArray();
            }

            this.Partes = Processo.Partes.Select(x => new ParteDeProcesso(x)).ToArray();

            if (Processo.Pedidos.SafeCount() > 0)
            {
                this.Pedidos = Processo.Pedidos.Select(x => new PedidoDeProcesso(x)).ToArray();
            }

            if (Processo.Audiencias.SafeCount() > 0)
            {
                this.Audiencias = Processo.Audiencias.Select(x => new Audiencia(x)).ToArray();
            }


            if (Processo.Natureza is not null) this.Natureza = new NaturezaJuridica(Processo.Natureza);
            if (Processo.Unidade is not null) this.Unidade = new Unidade(Processo.Unidade);
            if (Processo.Unidade2 is not null) this.Unidade2 = new Unidade(Processo.Unidade2);
            if (Processo.Probabilidade is not null) this.Probabilidade = new Probabilidade(Processo.Probabilidade);
            if (Processo.Status is not null) this.Status = new Status(Processo.Status);
            if (Processo.Tipo is not null) this.Tipo = new Tipo(Processo.Tipo);
            if (Processo.ResultadoProcessual is not null) this.ResultadoProcessual = new ResultadoProcessual(Processo.ResultadoProcessual);

        }
        public Processo(DTOs.Processo Processo,
            IOperadoresSource OperadoresSource,
            IObjetoFactory<TiposObjetosJuridicos> ObjetoFactory)
        {

            Processo.Adapt(this);
            this.Partes = Processo.Partes.Select(x => new ParteDeProcesso(x)).ToArray();

            if (Processo.Pedidos.SafeCount() > 0)
            {
                this.Pedidos = Processo.Pedidos.Select(x => new PedidoDeProcesso(x)).ToArray();
            }

            if (Processo.Audiencias.SafeCount() > 0)
            {
                this.Audiencias = Processo.Audiencias.Select(x => new Audiencia(x)).ToArray();
            }

            if (Processo.Arquivos.SafeCount() > 0)
            {
                this.Arquivos = Processo.Arquivos.Select(x => new Arquivo(x, OperadoresSource)).ToArray();
            }

            if (Processo.RefIDs.NaturezaID > 0) this.Natureza = new NaturezaJuridica(ObjetoFactory.ObterObjeto<DTOs.NaturezaJuridica>(TiposObjetosJuridicos.NATUREZA_JURIDICA, Processo.RefIDs.NaturezaID));
            if (Processo.RefIDs.UnidadeID > 0) this.Unidade = new Unidade(ObjetoFactory.ObterObjeto<DTOs.Unidade>(TiposObjetosJuridicos.UNIDADE, Processo.RefIDs.UnidadeID));
            if (Processo.RefIDs.Unidade2ID > 0) this.Unidade2 = new Unidade(ObjetoFactory.ObterObjeto<DTOs.Unidade>(TiposObjetosJuridicos.UNIDADE, Processo.RefIDs.UnidadeID));
            if (Processo.RefIDs.ProbabilidadeID > 0) this.Probabilidade = new Probabilidade(ObjetoFactory.ObterObjeto<DTOs.Probabilidade>(TiposObjetosJuridicos.PROBABILIDADE, Processo.RefIDs.ProbabilidadeID));
            if (Processo.RefIDs.StatusID > 0) this.Status = new Status(ObjetoFactory.ObterObjeto<DTOs.Status>(TiposObjetosJuridicos.STATUS, Processo.RefIDs.StatusID));
            if (Processo.RefIDs.TipoID > 0) this.Tipo = new Tipo(ObjetoFactory.ObterObjeto<DTOs.Tipo>(TiposObjetosJuridicos.TIPO, Processo.RefIDs.TipoID));
            if (Processo.RefIDs.ProbabilidadeID > 0) this.Probabilidade = new Probabilidade(ObjetoFactory.ObterObjeto<DTOs.Probabilidade>(TiposObjetosJuridicos.PROBABILIDADE, Processo.RefIDs.ProbabilidadeID));
            if (Processo.RefIDs.ResultadoProcessualID > 0) this.ResultadoProcessual = new ResultadoProcessual(ObjetoFactory.ObterObjeto<DTOs.ResultadoProcessual>(TiposObjetosJuridicos.RESULTADO_PROCESSUAL, Processo.RefIDs.ResultadoProcessualID));

        }

        public Tipo Tipo { get; set; }

        public Status Status { get; set; }

        public int RegistroID { get; set; }
        public int ClienteID { get; set; }
        public string Numero { get; set; }
        public NaturezaJuridica Natureza { get; set; }
        [AdaptIgnore]
        public ParteDeProcesso[] Partes { get; set; }
        [AdaptIgnore]
        public PedidoDeProcesso[] Pedidos { get; set; }
        public Unidade Unidade { get; set; }
        [AdaptIgnore()]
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
        public Probabilidade Probabilidade { get; set; }
        public ResultadoProcessual ResultadoProcessual { get; set; }
        [AdaptIgnore]
        public Arquivo[] Arquivos { get; set; }
    }
}
