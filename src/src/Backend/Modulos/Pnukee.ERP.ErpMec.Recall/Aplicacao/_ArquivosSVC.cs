using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.Aplicacao
{
    internal partial class RecallService
    {
        public EspacoEmDisco ObterEspacoUtilizado(int ClienteID)
        {
            var Configs = this.ObterConfigsDoCliente(ClienteID);
            return Data.ObterEspacoUtilizado(ClienteID, Configs.EspacoEmDiscoContratado);
        }


        public Arquivo ObterArquivoDoStorage(ArquivoInfo Arquivo)
        {

            var Ret = new Arquivo()
            {
                ClienteID = Arquivo.ClienteID,
                CloudFilename = Arquivo.CloudFilename,
                OriginalFileName = Arquivo.Nome,
                RegistroID = Arquivo.RegistroID
            };


            var RetFile = Sistema.Storage.ObterArquivo(Arquivo.CloudFilename);
            if (!RetFile)
            {
                return null;
            }

            Ret.Dados = RetFile.Retorno;

            return Ret;
        }
        public ArquivoInfo ObterArquivoInfoPeloID(int ArquivoID)
        {
            return Data.ObterArquivoInfoPeloID(ArquivoID);
        }

        public ArquivoInfo[] OterArquivosDoRecall(RecallIdent Recall)
        {
            return Data.ObterArquivosDoRecall(Recall.RegistroID);
        }

    }
}
