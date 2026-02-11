namespace Pnukee.ERP.Web.WebControls.Elementos
{
    /// <summary>
    /// Coloca um Ícone e um titulo no card
    /// </summary>
    public class IconTitulo : WebControl, ITituloCardElement
    {
        public IconTitulo(string IconClass, string Titulo, bool IconeDireita = false) : base("h6", "hstack gap-2 mb-0")
        {
            this.IconClass = IconClass ?? throw new ArgumentNullException(nameof(IconClass));
            this.IconeDireita = IconeDireita;
            this.Texto = Titulo ?? throw new ArgumentNullException(nameof(Titulo));
        }

        public string IconClass { get; }
        public bool IconeDireita { get; }

        protected override void ContruirComponente()
        {
            if (this.IconeDireita)
            {
                this.Append("i", IconClass);
                this.InserirTexto(Texto);
            } else
            {
                this.InserirTexto(Texto);
                this.Append("i", IconClass);
            }

        }

        #region Implementation of ITituloCardElement

        public string Texto { get; }

        #endregion

        #region Implementation of ICardElement

        public string ObterContainerClass()
        {
            return null;
        }

        #endregion
    }
}
