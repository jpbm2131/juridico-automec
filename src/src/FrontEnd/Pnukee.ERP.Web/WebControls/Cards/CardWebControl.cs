using Pnukee.ERP.Web.WebControls.Footers;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.WebControls

{
    public class CardWebControl : WebControl
    {
        public CardWebControl(WebControl CardBody, CardHeader CardHeader, CardFooter CardFooter) : base("div", "card")
        {
            this.CardBody = CardBody ?? throw new ArgumentNullException(nameof(CardBody));
            this.CardHeader = CardHeader ?? throw new ArgumentNullException(nameof(CardHeader));
            this.CardFooter = CardFooter ?? throw new ArgumentNullException(nameof(CardFooter));

        }

        public CardWebControl(WebControl CardBody, CardHeader CardHeader) : base("div", "card")
        {
            this.CardBody = CardBody ?? throw new ArgumentNullException(nameof(CardBody));
            this.CardHeader = CardHeader ?? throw new ArgumentNullException(nameof(CardHeader));

        }
        public CardWebControl(WebControl CardBody) : base("div", "card")
        {
            this.CardBody = CardBody ?? throw new ArgumentNullException(nameof(CardBody));
        }

        public WebControl CardBody { get; }
        public CardHeader CardHeader { get; }
        public CardFooter CardFooter { get; }

        protected override void ContruirComponente()
        {
            if (this.CardHeader is not null)
            {
                this.Controls.Add(CardHeader);
            }

            this.Controls.Add(this.CardBody);

            if (this.CardFooter is not null)
            {
                this.Controls.Add(CardHeader);
            }
        }
    }
}
