using Newtonsoft.Json;
using Pnukee.ERP.Core.BackEnd.Kernel;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Juridico.Aplicacao
{
    public abstract class JuridicoAPPBase : AplicacaoBase
    {
        protected JuridicoAPPBase(ISistema Sistema, JuridicoService Service) : base(Sistema)
        {
            this.Service = Service ?? throw new ArgumentNullException(nameof(Service));
        }

        protected internal JuridicoService Service { get; }

        public RetOk ConfirmarPropriedade(IObjetoDeCliente Objeto, int ClienteID, string IdentificacaoDoObjeto)
        {
            if (Objeto.ClienteID.Equals(ClienteID))
            {
                return new RetOk();
            }

            var TypeName = IdentificacaoDoObjeto.IsNullOrEmpty() ? Objeto.GetType().FullName : $" '{IdentificacaoDoObjeto}'";

            var ExtraData = new
            {
                Objeto = TypeName,
                DonoDoObjeto = Objeto.ClienteID,
                ClienteNaoAutorizado = ClienteID
            };

            var JExtraData = JsonConvert.SerializeObject(ExtraData);

            var Ident = IdentificacaoDoObjeto.IsNullOrEmpty() ? string.Empty : $" '{IdentificacaoDoObjeto}'";
            var Ex = new ERPNotFoundException($"O objeto {Ident} não foi localizado", new ERPSecurityException("Tentativa de acesso a recurso não autorizado", JExtraData));
            this.Log.AddVar("ExtraData", ExtraData).ToError(Ex, $"Houve tentativa de acesso a um objeto proibido");
            return new RetOk();

        }

    }
}
