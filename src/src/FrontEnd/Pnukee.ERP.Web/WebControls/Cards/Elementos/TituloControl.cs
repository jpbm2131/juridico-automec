namespace Pnukee.ERP.Web.WebControls.Elementos
{
    public class TituloControl : WebControl, ICardElement
    {
        public TituloControl(string Titulo) : this(new Titulo(Titulo), null)
        {

        }
        public TituloControl(string Titulo, WebControl Control) : this(new Titulo(Titulo), Control)
        {

        }

        public TituloControl(ITituloCardElement Titulo, WebControl Control)
        {
            this.Titulo = Titulo;
            this.Control = Control;
        }

        public ITituloCardElement Titulo { get; }
        public WebControl Control { get; }

        protected override void ContruirComponente()
        {
            this.Controls.Add((WebControl)Titulo);

            if (Control is not null)
            {
                this.Controls.Add(Control);
            }

        }
        #region Implementation of ICardElement

        public virtual string ObterContainerClass()
        {
            return null;
        }

        #endregion
    }
}
