namespace Pnukee.ERP.Web.WebControls
{
    public class ActionButtonsWebControl : WebControl
    {
        public ActionButtonsWebControl(ActionButtonWebControl ActionButton) : this(new[] { ActionButton })
        {



        }
        public ActionButtonsWebControl(params ActionButtonWebControl[] ActionButtons) : base("div", "action-buttons")
        {
            this.ActionButtons = ActionButtons;
        }

        protected override void ContruirComponente()
        {
            if (BotoesDemarcados)
            {
                AddClass("action-buttons-marked");
            }

            AddClass("action-buttons-sz-" + this.Tamanho.ToString().ToLowerInvariant());

            foreach (var ActionButton in ActionButtons)
            {
                this.Controls.Add(ActionButton);
            }

        }
        public ActionButtonWebControl[] ActionButtons { get; }
        public bool BotoesDemarcados { get; set; }
        public TamanhosActionButtons Tamanho { get; set; }
    }

    public enum TamanhosActionButtons
    {
        NORMAL,
        MINI,
        PEQUENO,
        GRANDE
    }
}
