using Pnukee.ERP.ErpMec.Recall.Data.Fillers;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD;
using Pnukee.Framework.Net.Data.BD.PostgreSQL;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Factoryes
{
    internal class ProprietariosFactory
    {
        protected SQLSelectBuilder SQLBuilder => new SQLSelectBuilder(new PostgreSQLSQLSelectBuilderDirector());
        public BDConector BDConector { get; }

        private readonly RecallDSvc _Data;


        public ProprietariosFactory(RecallDSvc Data)
        {
            _Data = Data;
            this.BDConector = Data.ObterBDConector();

        }


        public Proprietario[] ObterProprietariosDosVeiculos(Veiculo[] Veiculos)
        {

            using var CN = _Data.ObterBDConector().Conectar();

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterProprietariosDosVeiculos(SQLBuilder, Veiculos.Select(x => x.RegistroID).ToArray()));
            var Proprietarios = new ProprietarioFiller(DP).ObterListaPopulada();
            if (Proprietarios.Length == 0) return Array.Empty<Proprietario>();

            var ProprietarioIDs = Proprietarios.Select(x => x.RegistroID).ToArray();

            using var DPEnd = new ADODataPackSource(BDConector, SQLProvRecall.ObterEnderecosDosProprietarios(SQLBuilder, ProprietarioIDs));
            var Enderecos = new EnderecoDeProprietarioFiller(DPEnd).ObterListaPopulada();

            using var DPTels = new ADODataPackSource(BDConector, SQLProvRecall.ObterTelefonesDeProprietarios(SQLBuilder, ProprietarioIDs));
            var Telefones = new TelefoneFiller(DPTels).ObterListaPopulada();

            using var DPEmails = new ADODataPackSource(BDConector, SQLProvRecall.ObterEmailsDeProprietarios(SQLBuilder, ProprietarioIDs));
            var Emails = new EmailFiller(DPEmails).ObterListaPopulada();

            using var DPPropLogs = new ADODataPackSource(BDConector, SQLProvRecall.ObterLogs(SQLBuilder, LogSources.PROPRIETARIO, ProprietarioIDs));
            var PropLogs = RegistroDeLog.DoDataSource(DPPropLogs);

            using var DPTelsLogs = new ADODataPackSource(BDConector, SQLProvRecall.ObterLogs(SQLBuilder, LogSources.TELEFONE, Telefones.Select(x => x.RegistroID).ToArray()));
            var TelsLogs = RegistroDeLog.DoDataSource(DPTelsLogs);

            using var DPEmaisLogs = new ADODataPackSource(BDConector, SQLProvRecall.ObterLogs(SQLBuilder, LogSources.EMAIL, Emails.Select(x => x.RegistroID).ToArray()));
            var EmailsLogs = RegistroDeLog.DoDataSource(DPEmaisLogs);

            this.AgregarEnderecos(Proprietarios, Enderecos);
            this.AgregarLogs(Emails, EmailsLogs);
            this.AgregarLogs(Telefones, TelsLogs);
            this.AgregarLogs(Proprietarios, PropLogs);
            this.AgregarContatos(Proprietarios, Emails, Telefones);

            return Proprietarios;

        }

        private void AgregarContatos(Proprietario[] Proprietarios, RegistroDeEmail[] Emails, RegistroDeTelefone[] Telefones)
        {
            foreach (var Prop in Proprietarios)
            {
                Prop.Contatos = new Contatos(Prop.RegistroID)
                {
                    Emails = Emails.Where(x => x.RefIDs.ProprietarioID.Equals(Prop.RegistroID)).ToArray(),
                    Telefones = Telefones.Where(x => x.RefIDs.ProprietarioID.Equals(Prop.RegistroID)).ToArray()
                };
            }
        }

        private void AgregarLogs(ILogSource[] Sources, RegistroDeLog[] Logs)
        {
            foreach (var Source in Sources)
            {
                Source.Logs = Logs.Where(x => x.SourceID.Equals(((IObjetoIndexado)Source).RegistroID)).ToArray();
                Source.Logs = Source.Logs.OrderBy(x => x.Data).ToArray();
            }

        }

        private void AgregarEnderecos(Proprietario[] Proprietarios, EnderecoDeProprietario[] Enderecos)
        {

            foreach (var Prop in Proprietarios)
            {
                Prop.Enderecos = Enderecos.Where(x => x.RefIDs.ProprietarioID.Equals(Prop.RegistroID)).ToArray();
            }

        }

        public Proprietario[] ObterProprietariosDoVeiculo(Veiculo Veiculo)
        {

            return ObterProprietariosDosVeiculos(new[] { Veiculo });

        }
    }
}
