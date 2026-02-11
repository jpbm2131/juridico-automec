using Mapster;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response
{
    public class Audiencia : ObjetoIndexado, IResponseModel
    {
        public Audiencia(DTOs.Audiencia Audiencia)
        {
            Audiencia.Adapt(this);
            var Horario = Audiencia.Hora.Split(":");
            this.Data = Audiencia.Data.SomenteData().AddHours(Convert.ToInt32(Horario[0])).AddMinutes(Convert.ToInt32(Horario[1]));
        }

        public DateTime Data { get; set; }

    }
}
