using Humanizer;
using Pnukee.ERP.Web.Modulos.Recall.Models;

namespace Pnukee.ERP.Web.WebControls
{
    public class EspacoEmDiscoIndicadorWebControl : WebControl
    {
        public IEspacoEmDisco EspacoEmDisco { get; }

        public EspacoEmDiscoIndicadorWebControl(IEspacoEmDisco EspacoEmDisco)
        {
            this.EspacoEmDisco = EspacoEmDisco;
        }
        protected override void ContruirComponente()
        {

            if (EspacoEmDisco is null)
            {
                ContruirFalhaInfo();
                return;
            }

            var Percentual = 0;
            if (EspacoEmDisco.EspacoUtilizado > 0 && EspacoEmDisco.EspacoContratado > 0)
            {
                Percentual = Convert.ToInt32(Math.Round(Math.Ceiling((double)EspacoEmDisco.EspacoUtilizado / EspacoEmDisco.EspacoContratado * 100), 0));
            }

            if (Percentual < 0) Percentual = 0;
            if (Percentual > 100) Percentual = 100;

            var Cor = "bg-teal";

            if (Percentual is >= 70 and < 85)
            {
                Cor = "bg-warning";
            } else if (Percentual >= 80)
            {
                Cor = "bg-danger";
            }

            var GBEspaco = EspacoEmDisco.EspacoContratado.Bytes();

            this.Controls.Add(new ProgressBarWebControl((byte)Percentual, Cor)
            {
                PreTexto = "Uso:",
                PosTexto = GBEspaco.ToString().Replace(" ", ""),
                ToolTip = "Uso de Espaço " + Percentual + "%"
            });
        }

        private void ContruirFalhaInfo()
        {
            this.AddClass("text-danger text-center");
            this.InserirTexto("Não foi possível carregar dados de uso de espaço");

        }
    }
}
