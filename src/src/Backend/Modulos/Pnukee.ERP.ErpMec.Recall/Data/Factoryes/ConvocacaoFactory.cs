using Pnukee.ERP.ErpMec.Recall.Data.Fillers;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.BD;
using Pnukee.Framework.Net.Data.BD.PostgreSQL;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Factoryes
{
    internal class ConvocacaoFactory
    {
        protected SQLSelectBuilder SQLBuilder => new SQLSelectBuilder(new PostgreSQLSQLSelectBuilderDirector());
        public BDConector BDConector { get; }

        private readonly RecallDSvc _Data;
        private readonly VeiculosFactory _VeiculosFactory;


        public ConvocacaoFactory(RecallDSvc Data, VeiculosFactory veiculosFactory)
        {
            _Data = Data;
            _VeiculosFactory = veiculosFactory;
            this.BDConector = Data.ObterBDConector();

        }

        public ConvocacaoAgregada ConstruirConvocacaoDoVeiculo(Veiculo Veiculo)
        {

            using var CN = BDConector.Conectar();

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterConvocacaoDoVeiculo(SQLBuilder, Veiculo.RegistroID));
            var Convocacao = (ConvocacaoAgregada)new ConvocacaoFiller(DP, new ConvocacaoAgregada()).ObterObjetoPopulado();

            if (Convocacao is null) return null;

            using var DPConvocacaoLogs = new ADODataPackSource(BDConector, SQLProvRecall.ObterLogs(SQLBuilder, LogSources.CONVOCACAO, new[] { Convocacao.RegistroID }));
            var ConvocacaoLogs = RegistroDeLog.DoDataSource(DPConvocacaoLogs);

            using var DPConvocacaoObs = new ADODataPackSource(BDConector, SQLProvRecall.ObterConvocacaoObs(SQLBuilder, Convocacao.RegistroID));
            var ConvocacaoObs = new ObservacaoDeConvocacaoFiller(DPConvocacaoObs).ObterListaPopulada();


            Convocacao.Recall = _Data.ObterRecall(Veiculo.RefIDs.RecallID);
            Convocacao.Veiculo = Veiculo;
            Convocacao.Logs = ConvocacaoLogs;
            Convocacao.Agendamentos = ObterAgendamentos(Convocacao);
            Convocacao.Observacoes = ConvocacaoObs;

            return Convocacao;

        }

        private Agendamento[] ObterAgendamentos(ConvocacaoAgregada Convocacao)
        {


            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterAgendamentos(SQLBuilder, Convocacao.RegistroID));
            var Agendamentos = new AgendamentoFiller(DP).ObterListaPopulada();

            if (!Agendamentos.Any()) return Agendamentos;

            using var DPLogs = new ADODataPackSource(BDConector, SQLProvRecall.ObterLogs(SQLBuilder, LogSources.AGENDAMENTO, Agendamentos.Select(x => x.RegistroID).ToArray()));
            var AgendamentosLogs = RegistroDeLog.DoDataSource(DPLogs);


            foreach (Agendamento Agendamento in Agendamentos)
            {
                Agendamento.Logs = AgendamentosLogs.Where(X => X.SourceID.Equals(Agendamento.RegistroID)).ToArray();
            }

            return Agendamentos;
        }

        public ConvocacaoAgregada ConstruirConvocacaoAgregada(int ConvocacaoID)
        {
            using var CN = BDConector.Conectar();

            var VeiculoID = _Data.ObterVeiculoIDDaConvocacao(ConvocacaoID);
            if (VeiculoID == 0)
            {
                return null;
            }

            return ConstruirConvocacaoDoVeiculo(_VeiculosFactory.ConstruirVeiculo(VeiculoID));
        }
    }
}
