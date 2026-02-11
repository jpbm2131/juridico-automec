using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Pnukee.ERP.Interfaces.BackEnd.Attributes;

namespace Pnukee.ERP.API.Inicializacao
{
    public class ConstrollerConventionFilter : IActionModelConvention
    {
        public bool AppPrivada { get; }

        public ConstrollerConventionFilter(bool AppPrivada)
        {
            this.AppPrivada = AppPrivada;
        }

        #region Implementation of IActionModelConvention

        public void Apply(ActionModel action)
        {
            var Attrs = action.Controller.Attributes;
            var ControllerPrivado = Attrs.Any(x => x is APIPrivadaAttribute);

            action.ApiExplorer.IsVisible = this.AppPrivada ? ControllerPrivado : !ControllerPrivado;
        }

        #endregion
    }
}
