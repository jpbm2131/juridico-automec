using Mapster;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Request
{
    public class ProcessoNovo : ProcessoBase
    {
        public NovaAudiencia Audiencia { get; set; }
        public NovaParteDeProcesso[] Partes { get; set; }
        public NovoPedidoDeProcesso[] Pedidos { get; set; }
        public string[] ArquivosCodes { get; set; }
        public DTOs.Processo ObterDTO()
        {
            var Ret = new DTOs.Processo();
            this.Adapt(Ret);

            Ret.SetRefIDs(new DTOs.Processo.ProcIDs()
            {
                NaturezaID = this.NaturezaID,
                ProbabilidadeID = this.ProbabilidadeID,
                StatusID = this.StatusID,
                ResultadoProcessualID = this.ResultadoProcessualID,
                UnidadeID = this.UnidadeID,
                Unidade2ID = this.Unidade2ID,
                TipoID = this.TipoID
            });

            if (this.Audiencia is not null)
            {
                var DTOAudiencia = new DTOs.Audiencia();
                this.Audiencia.Adapt(DTOAudiencia);
                Ret.Audiencias = new[] { DTOAudiencia };
            }

            Ret.Partes = this.Partes.Select(x => x.Adapt(new DTOs.ParteDeProcesso())).ToArray();

            if (this.Pedidos.SafeCount() > 0)
            {
                Ret.Pedidos = this.Pedidos.Select(x => x.Adapt(new DTOs.PedidoDeProcesso())).ToArray();
            }


            return Ret;

        }


    }
}
