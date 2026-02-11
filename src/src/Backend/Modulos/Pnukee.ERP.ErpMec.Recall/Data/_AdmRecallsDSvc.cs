using Pnukee.ERP.ErpMec.Recall.Data.Factoryes;
using Pnukee.ERP.ErpMec.Recall.Data.Fillers;
using Pnukee.ERP.ErpMec.Recall.Data.SaverSets;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data
{
    internal partial class RecallDSvc
    {
        public DTOs.Recall[] ObterRecallsDoCliente(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterRecallsDoCliente(SQLBuilder, ClienteID));
            return new RecallFiller(DP).ObterListaPopulada();
        }

        public StatusDeListaDeRecall ObterStatusDaListaDeRecal(RecallIdent Recall)
        {
            return (StatusDeListaDeRecall)BDConector.ObterFlag<short>(SQLProvRecall.ObterStatusDaListaDeRecal(Recall.RegistroID), (short)StatusDeListaDeRecall.INDEFINIDA);
        }

        public RetOk ExcluirListaAtual(RecallIdent Recall)
        {
            return BDConector.ExecutarSQL(SQLProvRecall.ExcluirListaAtual(Recall));
        }

        public RetornoDeOperacao<ListaDeRecall> CriarListaDeRecall(ListaDeRecall Lista)
        {
            return Salvar(new ListaDeRecallSaverSet(Lista));
        }

        public void InvalidarLista(int ListaID)
        {
            BDConector.ExecutarSQL(SQLProvRecall.AlterarStatusDaLista(ListaID, StatusDeListaDeRecall.ERRO));
        }

        public ListaDeRecall ObterListaDeRecall(RecallIdent Recall)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterListaDeRecall(SQLBuilder, Recall.RegistroID));
            return new ListaDeRecallFiller(DP).ObterObjetoPopulado();
        }

        public void PopularListaDeRecallAgregada(ListaDeRecallAgregada ListaAgregada)
        {
            using var CN = IniciarConexao();

            ListaAgregada.Veiculos = ObterVeiculosDaLista(ListaAgregada.RegistroID);


        }

        public Veiculo[] ObterVeiculosDaLista(int ListaID)
        {

            var Factory = new VeiculosFactory(this, new ProprietariosFactory(this));
            return Factory.ObterVeiculosDaLista(ListaID);

        }

        private Proprietario[] ObterProprietariosDosVeiculos(Veiculo[] Veiculos)
        {
            var Factory = new ProprietariosFactory(this);
            return Factory.ObterProprietariosDosVeiculos(Veiculos);
        }

        public AutorizacaoDeConvocacaoDeCidade[] ObterCidadesAutorizadasDaLista(int ListaID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterCidadesAutorizadasDaLista(SQLBuilder, ListaID));
            return new CidadeSelecionadaFiller(DP).ObterListaPopulada();

        }

        public RetOk SalvarAutorizacaoDaCidade(AutorizacaoDeConvocacaoDeCidade Autorizacao)
        {
            return Salvar(new AutorizacaoDeConvocacaoDeCidadeSaverSet(Autorizacao)).ToRetOk();
        }

        public Transacao[] ObterTransacoesDeConsultas(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterTransacoesDeConsultas(SQLBuilder, ClienteID));
            return new TransacaoDeConsultaFiller(DP).ObterListaPopulada((DP) => new Transacao(TransacaoMonetariaTipo.DEBITO));
        }

        public Transacao[] ObterTransacoesDePgtosDeConsultas(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterTransacoesDePgtosDeConsultas(SQLBuilder, ClienteID));
            return new TransacaoDePgtoDeConsultaFiller(DP).ObterListaPopulada();
        }
    }
}
