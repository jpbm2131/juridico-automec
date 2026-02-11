using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    public class RegistroDeTelefone : ObjetoIndexado, ILogSource
    {
        private ObjRefIDs _RefIDs;

        public RegistroDeTelefone()
        {

        }

        public RegistroDeTelefone(string Telefone)
        {
            this.Telefone = Telefone.SomenteNumeros();
        }
        public string Telefone { get; set; }
        public StatusDeTelefoneDeProprietario Status { get; set; }

        public ObjRefIDs RefIDs => _RefIDs ??= new ObjRefIDs();

        public class ObjRefIDs
        {
            public int ProprietarioID { get; set; }
        }

        #region Implementation of ILogSource

        public RegistroDeLog[] Logs { get; set; }

        public bool Pendente
        {
            get
            {
                switch (this.Status)
                {
                    case StatusDeTelefoneDeProprietario.LISTADO:
                    case StatusDeTelefoneDeProprietario.INDICADO:
                    case StatusDeTelefoneDeProprietario.RETORNAR:
                    case StatusDeTelefoneDeProprietario.ATUALIZADO:
                        return true;
                    case StatusDeTelefoneDeProprietario.PROPRIETARIO_CONTATADO:
                    case StatusDeTelefoneDeProprietario.INVALIDO:
                    case StatusDeTelefoneDeProprietario.DESCARTADO:
                    case StatusDeTelefoneDeProprietario.SEM_CONTATO:
                    case StatusDeTelefoneDeProprietario.NAO_PROPRIETARIO:
                        return false;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

        }

        #endregion
    }

    public enum StatusDeTelefoneDeProprietario
    {
        LISTADO = 0,
        PROPRIETARIO_CONTATADO = 1,
        INVALIDO = 2,
        /// <summary>
        /// Este status é setado, quando um outro telefone do grupo invalida o número
        /// Exemplo: Se o telefone 1 descarta a necessidade de contato pelo telefone 2 - DESCARTADO.
        /// </summary>
        DESCARTADO = 3,
        INDICADO = 4,
        RETORNAR = 5,
        ATUALIZADO = 6,
        SEM_CONTATO = 7,
        NAO_PROPRIETARIO = 8
    }
}
