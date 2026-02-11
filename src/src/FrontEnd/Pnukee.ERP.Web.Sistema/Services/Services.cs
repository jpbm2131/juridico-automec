namespace Pnukee.ERP.Web.Sistema.Services
{
    public class Services
    {
        private readonly Sistema _Sistema;
        private AuthSvc _AuthSvc;

        public Services(Sistema Sistema)
        {
            _Sistema = Sistema;
        }

        public AuthSvc Auth => _AuthSvc ??= new AuthSvc(_Sistema);
    }
}
