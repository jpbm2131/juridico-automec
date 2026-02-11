namespace Pnukee.ERP.Web.WebControls.Elementos
{
    public class Titulo : WebControl, ITituloCardElement
    {


        public Titulo(string Texto) : base("h6", "mb-0")
        {
            if (string.IsNullOrWhiteSpace(Texto)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(Texto));
            this.Texto = Texto;
            this.InserirTexto(Texto);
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
