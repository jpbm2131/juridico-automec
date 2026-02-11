using Pnukee.ERP.ErpMec.Recall.Data.Fillers;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD;
using Pnukee.Framework.Net.Data.BD.PostgreSQL;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Factoryes
{
    internal class VeiculosFactory
    {
        protected SQLSelectBuilder SQLBuilder => new SQLSelectBuilder(new PostgreSQLSQLSelectBuilderDirector());
        public BDConector BDConector { get; }

        private readonly RecallDSvc _Data;
        private readonly ProprietariosFactory _ProprietariosFactory;


        public VeiculosFactory(RecallDSvc Data, ProprietariosFactory ProprietariosFactory)
        {
            _Data = Data;
            _ProprietariosFactory = ProprietariosFactory;
            this.BDConector = Data.ObterBDConector();

        }

        public Veiculo[] ObterVeiculosDaLista(int ListaID)
        {

            using var CN = _Data.ObterBDConector().Conectar();

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterVeiculosDaLista(SQLBuilder, ListaID));
            var Veiculos = new VeiculoFiller(DP).ObterListaPopulada();
            if (Veiculos.Length == 0) return Veiculos;


            using var DPVeiculosLogs = new ADODataPackSource(BDConector, SQLProvRecall.ObterLogs(SQLBuilder, LogSources.VEICULO, Veiculos.Select(x => x.RegistroID).ToArray()));
            var VeiculosLogs = RegistroDeLog.DoDataSource(DPVeiculosLogs);

            var Proprietarios = _ProprietariosFactory.ObterProprietariosDosVeiculos(Veiculos);

            foreach (var Veiculo in Veiculos)
            {
                Veiculo.Proprietarios = Proprietarios.Where(x => x.RefIDs.VeiculoID.Equals(Veiculo.RegistroID)).OrderBy(x => x.DataCadastro).ToArray();
                Veiculo.Logs = VeiculosLogs.Where(x => x.SourceID.Equals(Veiculo.RegistroID)).OrderBy(x => x.Data).ToArray();
            }

            return Veiculos;

        }

        public Veiculo[] ConstruirVeiculos(int[] VeiculoIDs)
        {

            if (VeiculoIDs.SafeCount() == 0)
            {
                return Array.Empty<Veiculo>();
            }

            using var CN = _Data.ObterBDConector().Conectar();

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterVeiculosPelosIDs(SQLBuilder, VeiculoIDs));
            var Veiculos = new VeiculoFiller(DP).ObterListaPopulada();
            if (Veiculos.Length == 0) return Veiculos;


            using var DPVeiculosLogs = new ADODataPackSource(BDConector, SQLProvRecall.ObterLogs(SQLBuilder, LogSources.VEICULO, Veiculos.Select(x => x.RegistroID).ToArray()));
            var VeiculosLogs = RegistroDeLog.DoDataSource(DPVeiculosLogs);

            var Proprietarios = _ProprietariosFactory.ObterProprietariosDosVeiculos(Veiculos);

            foreach (var Veiculo in Veiculos)
            {
                Veiculo.Proprietarios = Proprietarios.Where(x => x.RefIDs.VeiculoID.Equals(Veiculo.RegistroID)).OrderBy(x => x.DataCadastro).ToArray();
                Veiculo.Logs = VeiculosLogs.Where(x => x.SourceID.Equals(Veiculo.RegistroID)).OrderBy(x => x.Data).ToArray();
            }

            return Veiculos;

        }

        public Veiculo ConstruirVeiculo(int VeiculoID)
        {
            using var CN = _Data.ObterBDConector().Conectar();

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterVeiculosPelosID(SQLBuilder, VeiculoID));
            var Veiculo = new VeiculoFiller(DP).ObterObjetoPopulado();
            if (Veiculo is null) return null;

            using var DPVeiculoLogs = new ADODataPackSource(BDConector, SQLProvRecall.ObterLogs(SQLBuilder, LogSources.VEICULO, new[] { Veiculo.RegistroID }));
            var VeiculosLogs = RegistroDeLog.DoDataSource(DPVeiculoLogs);

            Veiculo.Proprietarios = _ProprietariosFactory.ObterProprietariosDoVeiculo(Veiculo);
            Veiculo.Logs = VeiculosLogs.OrderBy(x => x.Data).ToArray();

            return Veiculo;

        }
    }
}
