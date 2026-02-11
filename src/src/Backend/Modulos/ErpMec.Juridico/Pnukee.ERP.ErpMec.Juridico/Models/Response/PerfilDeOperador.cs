using Mapster;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response
{
    public class PerfilDeOperador : ObjetoNomeIndex, IResponseModel
    {
        public PerfilDeOperador(Interfaces.Modulos.PerfilDeOperador PerfilDeOperador)
        {

            PerfilDeOperador.Adapt(this);

        }

        public bool PerfilAdmin { get; set; }
        public string[] Permissoes { get; set; }
        public string[] Proibicoes { get; set; }
    }
}
