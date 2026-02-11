using Pnukee.Framework.Net;

namespace Pnukee.ERP.Interfaces.Gerais
{
    public class ObjetoIndexado : Objeto, IObjetoIndexado
    {
        #region Implementation of IObjetoIndexado

        public int RegistroID { get; set; }

        #endregion

        protected override string GetToString()
        {
            return this.GetType().Name + $" - [{this.RegistroID}]";
        }
    }


}
