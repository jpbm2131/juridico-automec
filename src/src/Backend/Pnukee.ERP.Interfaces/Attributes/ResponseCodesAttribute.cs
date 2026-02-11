namespace Pnukee.ERP.Interfaces.BackEnd.Attributes
{
    public class ResponseCodesAttribute : Attribute
    {
        public int[] ResponseCodes { get; }

        public ResponseCodesAttribute(params int[] ResponseCodes)
        {
            this.ResponseCodes = ResponseCodes;
        }

    }
}
