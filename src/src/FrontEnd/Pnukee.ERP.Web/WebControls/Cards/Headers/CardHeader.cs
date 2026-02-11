using Pnukee.ERP.Web.WebControls.Elementos;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls.Headers
{
    public class CardHeader : WebControl
    {

        public CardHeader(ICardElement Elemento) : this(new[] { Elemento })
        {
        }

        public CardHeader(ICardElement[] Elementos) : base("div", "card-header")
        {
            this.Elementos = Elementos.Select(x => (WebControl)x).ToArray();
        }

        public WebControl[] Elementos { get; }


        protected override void ContruirComponente()
        {

            Elementos.ForIn(x =>
            {
                if (x is ICardElement TituloItem)
                {
                    var ContainerClass = ((ICardElement)x).ObterContainerClass();
                    if (!ContainerClass.IsNullOrEmpty())
                    {
                        this.AddClass(ContainerClass);
                    }

                }

                x.Render();

                x.Controls.ForIn(y =>
                {
                    this.Controls.Add(y);
                });

            });
        }



    }
}
