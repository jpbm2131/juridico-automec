using System.Collections;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.WebControls;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.WebControls
{
    public class GridAgendamentos : GridWebControlBase
    {
        private readonly Agendamento[] _Agendamentos;

        public GridAgendamentos(Agendamento[] Agendamentos) : base(false, false, false, false)
        {
            _Agendamentos = Agendamentos;
            this.AddClass("c-grid-agendamento js-grid-agendamento");
        }

        #region Overrides of GridWebControlBase

        protected override IEnumerable ObterDadosDoGrid()
        {
            return _Agendamentos;
        }

        protected override TBody CriarBody()
        {

            var TBodyRet = TBody.CriarBuffer();
            var Idx = 1;

            foreach (Agendamento Agendamento in _Agendamentos)
            {

                var TD1 = new TD(Agendamento.DataAgendada.ToString("d"));
                var TD2 = new TD(Agendamento.Operador.Nome.PCase());
                TD TD3;
                TD TD4;

                if (Agendamento.Expirado && Agendamento.Status == StatusDeAgendamento.AGENDADO)
                {
                    TD3 = new TD(new BadgeWebControl("Vencido", "badge-status-0", false));
                } else
                {
                    TD3 = new TD(new BadgeWebControl(Agendamento.Status.ToNome(), "badge-status-" + ((int)Agendamento.Status).ToString(), false));
                }

                if (
                    Agendamento.Expirado &&
                    _Agendamentos.Length == Idx &&
                    Agendamento.Status == StatusDeAgendamento.AGENDADO)
                {

                    TD4 = new TD(new ActionButtonsWebControl(new ConfirmActionButton(), new CancelActionButton()), ColAlinhamentos.DIREITA);
                    TD4.CssClass = "d-flex";

                } else
                {
                    if (Agendamento.Status == StatusDeAgendamento.AGENDADO)
                    {
                        TD4 = new TD(new ActionButtonsWebControl(new CancelActionButton()), ColAlinhamentos.DIREITA);
                        TD4.CssClass = "d-flex";

                    } else
                    {
                        TD4 = new TD(string.Empty);
                    }
                }



                var TR = new TR(TD1, TD2, TD3, TD4);
                TR.AddAttribute("data-registro-id", Agendamento.RegistroID.ToString());
                TBodyRet.Add(TR);

                Idx++;
            }

            return new TBody(TBodyRet.ToArray());
        }

        protected override THeader CriarHeader()
        {
            return new THeader(TableHeaderRow.Gerar("Data", "Operador", "Status", string.Empty));
        }

        protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            DefaultConfigs.ZebradoLinhas = false;
            return DefaultConfigs;
        }

        #endregion
    }
}
