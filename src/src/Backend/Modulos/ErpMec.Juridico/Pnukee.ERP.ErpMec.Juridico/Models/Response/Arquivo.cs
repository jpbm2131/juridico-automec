using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response
{
    public class Arquivo : NomeIndex
    {
        public Arquivo(ArquivoInfo Arquivo, IOperadoresSource OperadoresSource) : base(Arquivo)
        {
            this.Tamanho = Arquivo.Tamanho;
            this.Data = Arquivo.Data;
            this.Operador = (IObjetoNomeIndex)OperadoresSource.ObterOperador(Arquivo.OperadorID, Arquivo.ClienteID);
        }


        public long Tamanho { get; set; }
        public DateTime Data { get; set; }
        public IObjetoNomeIndex Operador { get; set; }


    }
}
