using System.ComponentModel.DataAnnotations;
using Mapster;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Request
{
    public class Processo : ProcessoBase
    {
        [Required]
        public ParteDeProcesso[] Partes { get; set; }
        public PedidoDeProcesso[] Pedidos { get; set; }
        public Audiencia[] Audiencias { get; set; }

        public DTOs.Processo ObterDTO()
        {
            var Ret = new DTOs.Processo();
            this.Adapt(Ret);

            Ret.SetRefIDs(new DTOs.Processo.ProcIDs()
            {
                NaturezaID = this.NaturezaID,
                ProbabilidadeID = this.ProbabilidadeID,
                ResultadoProcessualID = this.ResultadoProcessualID,
                UnidadeID = this.UnidadeID,
                Unidade2ID = this.Unidade2ID,
                StatusID = this.StatusID,
                TipoID = this.TipoID
            });

            Ret.Partes = this.Partes.Select(x => x.Adapt(new DTOs.ParteDeProcesso())).ToArray();
            Ret.Audiencias = this.Audiencias.Select(x => x.Adapt(new DTOs.Audiencia())).ToArray();
            Ret.Pedidos = this.Pedidos.Select(x => x.Adapt(new DTOs.PedidoDeProcesso())).ToArray();

            return Ret;

        }
    }
}
