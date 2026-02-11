using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class ArquivoInfoFiller : DataFiller<ArquivoInfo>
    {
        public ArquivoInfoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public ArquivoInfoFiller(DataPackSource DataPackSource, ArquivoInfo Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<ArquivoInfo>

        protected override void Popular(ArquivoInfo o, DataPack Dados)
        {

            o.ClienteID = Dados.ObterDataInt("_clienteid");
            o.Tamanho = Dados.ObterDataLong("tamanho");
            o.Nome = Dados.ObterDataString("originalname");
            o.RegistroID = Dados.ObterDataInt("arquivoid");
            o.CloudFilename = Dados.ObterDataString("cloudname");
            o.Data = Dados.ObterDataDate("data");
            o.OperadorID = Dados.ObterDataInt("operadorid");
            o.DownloadCode = Dados.ObterDataString("localizador");
        }

        #endregion
    }
}
