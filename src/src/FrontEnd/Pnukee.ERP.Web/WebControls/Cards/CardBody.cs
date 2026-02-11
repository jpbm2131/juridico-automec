namespace Pnukee.ERP.Web.WebControls
{
    public class CardBody : WebControl
    {
        public WebControl Conteudo { get; }

        public CardBody(WebControl Conteudo) : base("card-body")
        {
            this.Conteudo = Conteudo;
        }
    }
}
