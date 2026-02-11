namespace Pnukee.ERP.Web.Pages
{
    public class PageTitle : Attribute
    {
        public PageTitle(string titulo)
        {
            Titulo = titulo;
        }

        public string Titulo { get; set; }
    }
}
