using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    public class RegistroDeEmail : ObjetoIndexado, ILogSource
    {
        public RegistroDeEmail()
        {

        }

        public RegistroDeEmail(string Email)
        {
            this.Email = Email;
        }
        private ObjRefIDs _RefIDs;

        public string Email { get; set; }

        public ObjRefIDs RefIDs => _RefIDs ??= new ObjRefIDs();
        public StatusDeEmailDeProprietario Status { get; set; }

        public class ObjRefIDs
        {
            public int ProprietarioID { get; set; }
        }

        #region Implementation of ILogSource

        public RegistroDeLog[] Logs { get; set; }

        #endregion
    }

    public enum StatusDeEmailDeProprietario
    {
        LISTADO = 0
    }
}
