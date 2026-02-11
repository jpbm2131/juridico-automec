using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Juridico.Data.SaverSets
{
    public class ArquivoSaverSet : SaverSet<RegistroDeArquivo>
    {
        public ArquivoSaverSet(RegistroDeArquivo Arquivo) : base(Arquivo)
        {
        }

        #region Overrides of SaverSet<RegistroDeArquivo>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("juridico_processos_arquivos", "arquivoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("_clienteid", o.ClienteID, BDDataTypes.INT);
            SP.Campos.Adicionar("originalname", o.Nome, BDDataTypes.STRING, 1024);
            SP.Campos.Adicionar("tamanho", o.Tamanho, BDDataTypes.BIGINT);
            SP.Campos.Adicionar("data", o.data, BDDataTypes.DATAHORA);
            SP.Campos.Adicionar("operadorid", o.OperadorID, BDDataTypes.INT);
            SP.Campos.Adicionar("cloudname", o.CloudName, BDDataTypes.STRING, 50);

            if (!o.Expiracao.isNullDate())
            {
                SP.Campos.Adicionar("expiracao", o.Expiracao, BDDataTypes.DATAHORA);
                SP.Campos.Adicionar("status", (int)o.Status, BDDataTypes.INT);

                if (o.Status != ArquivoStoredStatus.ERRO)
                {
                    SP.Campos.Adicionar("status", (int)ArquivoStoredStatus.ARMAZENADO_CONFIRMADO, BDDataTypes.INT);
                } else
                {
                    SP.Campos.Adicionar("status", (int)ArquivoStoredStatus.ERRO, BDDataTypes.INT);
                }

            } else
            {

                SP.Campos.Adicionar("expiracao", null, BDDataTypes.DATAHORA);
                SP.Campos.Adicionar("status", (int)o.Status, BDDataTypes.INT);
            }

            return SP;


        }

        #endregion
    }
}
