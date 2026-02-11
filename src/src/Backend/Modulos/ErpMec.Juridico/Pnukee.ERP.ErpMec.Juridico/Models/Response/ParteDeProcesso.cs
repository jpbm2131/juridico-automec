using Pnukee.ERP.Core.Responses.Models;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response
{
    public class ParteDeProcesso : NomeIndex
    {


        public ParteDeProcesso(DTOs.ParteDeProcesso Parte) : base(Parte)
        {
            this.PoloPassivo = Parte.PoloPassivo;
        }

        public bool PoloPassivo { get; set; }

    }
}
