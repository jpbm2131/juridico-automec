using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.DTOs;

public class RegistroDeLog : ObjetoIndexado
{
    public RegistroDeLog(LogSources SourceTipo, IObjetoIndexado Source, string Log, int? IntStatus = null) : this(SourceTipo, Source.RegistroID, Log, IntStatus)
    {

    }

    public RegistroDeLog(LogSources SourceTipo, int SourceID, string Log, int? IntStatus = null)
    {
        this.SourceTipo = SourceTipo;
        this.SourceID = SourceID;
        this.Log = Log;
        this.Data = DateTime.Now;
        this.Status = IntStatus;
    }

    public DateTime Data { get; set; }

    public LogSources SourceTipo { get; }
    public int SourceID { get; }
    public string Log { get; }
    public int OperadorID { get; set; }
    public bool SysLog => OperadorID == 0;
    public int? Status { get; set; }
    public string Observacoes { get; set; }

    public static RegistroDeLog[] DoDataSource(DataPackSource DP)
    {
        return new InternalFiller(DP).ObterListaPopulada((Dados) =>
        {
            var SourceTipo = Dados.ObterDataInt("source_tipo");
            var SourceID = Dados.ObterDataInt("source_id");
            var Log = Dados.ObterDataString("log");

            return new RegistroDeLog((LogSources)SourceTipo, SourceID, Log);

        });
    }

    internal class InternalFiller : DataFiller<RegistroDeLog>
    {
        public InternalFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public InternalFiller(DataPackSource DataPackSource, RegistroDeLog Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<RegistroDeLog>

        protected override void Popular(RegistroDeLog o, DataPack Dados)
        {
            o.Data = Dados.ObterDataDate("data");
            o.OperadorID = Dados.ObterDataInt("operadorid");
            o.Status = Dados.ObterDataNullInt("status");
            o.Observacoes = Dados.ObterDataString("observacoes");
        }

        #endregion
    }

}
