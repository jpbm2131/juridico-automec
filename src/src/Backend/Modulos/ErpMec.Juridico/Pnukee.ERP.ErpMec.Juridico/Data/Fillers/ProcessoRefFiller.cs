using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Juridico.Data.Fillers
{
    internal class ProcessoRefFiller : DataFiller<ProcessoRef>
    {
        public ProcessoRefFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public ProcessoRefFiller(DataPackSource DataPackSource, Processo Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Processo>

        protected override void Popular(ProcessoRef o, DataPack Dados)
        {
            o.RegistroID = Dados.ObterDataInt("processoid");
            o.ClienteID = Dados.ObterDataInt("_clienteid");
            o.Numero = Dados.ObterDataString("numero");
        }

        #endregion
    }
}
