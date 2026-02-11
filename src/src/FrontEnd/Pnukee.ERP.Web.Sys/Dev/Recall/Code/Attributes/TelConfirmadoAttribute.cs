using System;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Code.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class TelConfirmadoAttribute : Attribute
    {
        public bool Confirmado { get; }
        public string DescricaoDoStatus { get; }

        public TelConfirmadoAttribute(bool Confirmado, string DescricaoDoStatus)
        {
            this.Confirmado = Confirmado;
            this.DescricaoDoStatus = DescricaoDoStatus;
        }
    }
}
