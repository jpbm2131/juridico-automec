using Pnukee.ERP.Core.BackEnd.Dados;
using Pnukee.ERP.ErpMec.Juridico.Data.Fillers;
using Pnukee.ERP.ErpMec.Juridico.Data.SaverSets;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;
using Serilog;

namespace Pnukee.ERP.ErpMec.Juridico.Data
{
    public class JuridicoDSvc : DataLayer
    {
        public JuridicoDSvc(IConectores Conectores, ILogger Logger) : base(Conectores, Logger)
        {
        }

        public NaturezaJuridica[] ObterNaturezasJuridicasDoCliente(int ClienteID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterNaturezasJuridicasDoCliente(SQLBuilder, ClienteID));
            return new NaturezaJuridicaFiller(DP).ObterListaPopulada();

        }

        public RetOk SalvarNaturezaJuridica(NaturezaJuridica NaturezaJuridica)
        {
            return Salvar(new NaturezaJuridicaSaverSet(NaturezaJuridica)).ToRetOk();
        }

        public NaturezaJuridica ObterNaturezaJuridica(int RegistroID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterNaturezaJuridica(SQLBuilder, RegistroID));
            return new NaturezaJuridicaFiller(DP).ObterObjetoPopulado();
        }

        public RetOk ExclirNaturezaJuridica(int RegistroID)
        {
            return BDConector.ExecutarSQL(SQLProvJuridico.ExcluirNaturezaJuridica(RegistroID));
        }

        public Unidade[] ObterUnidadesDoCliente(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterUnidadesDoCliente(SQLBuilder, ClienteID));
            return new UnidadeFiller(DP).ObterListaPopulada();
        }

        public Unidade ObterUnidade(int UnidadeID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterUnidade(SQLBuilder, UnidadeID));
            return new UnidadeFiller(DP).ObterObjetoPopulado();

        }

        public RetOk SalvarUnidade(Unidade Unidade)
        {
            return Salvar(new UnidadeSaverSet(Unidade)).ToRetOk();
        }

        public RetOk ExcluirUnidade(int UnidadeID)
        {
            return BDConector.ExecutarSQL(SQLProvJuridico.ExcluirUnidade(UnidadeID));
        }


        public Probabilidade[] ObterProbabilidadesDoCliente(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterProbabilidadesDoCliente(SQLBuilder, ClienteID));
            return new ProbabilidadeFiller(DP).ObterListaPopulada();
        }

        public Probabilidade ObterProbabilidade(int ProbabilidadeID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterProbabilidade(SQLBuilder, ProbabilidadeID));
            return new ProbabilidadeFiller(DP).ObterObjetoPopulado();

        }

        public RetOk SalvarProbablilidade(Probabilidade Probabilidade)
        {
            return Salvar(new ProbabilidadeSaverSet(Probabilidade)).ToRetOk();
        }

        public RetOk ExcluirProbabilidade(int ProbabilidadeID)
        {
            return BDConector.ExecutarSQL(SQLProvJuridico.ExcluirProbabilidade(ProbabilidadeID));
        }

        public ResultadoProcessual[] ObterResultadosProcessuaisDoCliente(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterResultadosProcessuaisDoCliente(SQLBuilder, ClienteID));
            return new ResultadoProcessualFiller(DP).ObterListaPopulada();
        }

        public ResultadoProcessual ObteResultadoProcessual(int ResultadoProcessualID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterResultadoProcessual(SQLBuilder: SQLBuilder, ResultadoProcessualID));
            return new ResultadoProcessualFiller(DP).ObterObjetoPopulado();
        }

        public RetOk SalvarResultadoProcessual(ResultadoProcessual ResultadoProcessual)
        {
            return Salvar(new ResultadoProcessualSaverSet(ResultadoProcessual)).ToRetOk();
        }

        public RetOk ExcluirResultadoProcessual(int ResultadoProcessualID)
        {
            return BDConector.ExecutarSQL(SQLProvJuridico.ExcluirResultadoProcessual(ResultadoProcessualID));
        }

        public EspacoEmDisco ObterEspacoUtilizado(int ClienteID, long EspacoContratado)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterEspacoUtilizado(SQLBuilder: SQLBuilder, ClienteID));
            return new EspacoEmDiscoFiller(DP, new EspacoEmDisco(EspacoContratado)).ObterObjetoPopulado();

        }

        public JuridicoConfigs ObterConfigsDoCliente(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterConfigsDoCliente(SQLBuilder, ClienteID));
            return new JuridicoConfigsFiller(DP).ObterObjetoPopulado();
        }

        public RetOk RegistrarArquivo(RegistroDeArquivo Arquivo)
        {
            return Salvar(new ArquivoSaverSet(Arquivo)).ToRetOk();
        }

        public ArquivoInfo ObterArquivoInfoPeloID(int ArquivoID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterArquivoInfoPeloID(SQLBuilder, ArquivoID));
            return new ArquivoInfoFiller(DP).ObterObjetoPopulado();
        }
        public RetOk ExcluirRegistroDeArquivo(int ArquivoID)
        {
            return BDConector.ExecutarSQL(SQLProvJuridico.ExcluirRegistroDeArquivo(ArquivoID));

        }

        public RetOk SalvarProcesso(Processo Processo)
        {
            return Salvar(new ProcessoSaverSet(Processo)).ToRetOk();
        }

        public RetOk RemoverExpiracaoDosArquivos(int[] ArquivosIDs)
        {
            return BDConector.ExecutarSQL(SQLProvJuridico.RemoverExpiracaoDosArquivos(ArquivosIDs));
        }

        public RetOk MapearDeArquivos(int ProcessoID, int[] ArquivosIDs)
        {
            foreach (var ArquivoID in ArquivosIDs)
            {
                var Ret = BDConector.ExecutarSQL(SQLProvJuridico.CriarMapeamentoDeArquivoParaProcesso(ProcessoID, ArquivoID));
                if (!Ret)
                {
                    return Ret;
                }
            }


            return new RetOk();
        }

        public RetOk SalvarAudiencia(Audiencia Audiencia)
        {
            return Salvar(new AudienciaSaverSet(Audiencia)).ToRetOk();
        }

        public RetOk SalvarParte(ParteDeProcesso Parte)
        {
            return Salvar(new ParteSaverSet(Parte)).ToRetOk();
        }

        public RetOk SalvarPedido(PedidoDeProcesso Pedido)
        {
            return Salvar(new PedidoDeProcessoSaverSet(Pedido)).ToRetOk();
        }

        public ArquivoInfo[] ObterArquivosInfoDoProcesso(int ProcessoID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterArquivosInfoDoProcesso(SQLBuilder, ProcessoID));
            return new ArquivoInfoFiller(DP).ObterListaPopulada();
        }

        public bool ChecarProcessoExistePeloNumero(string ProcessoNumero, int ClienteID, int IgnorarParaID)
        {
            return BDConector.ObterFlag<long>(SQLProvJuridico.ObterQuantProcsPeloNumero(ProcessoNumero, ClienteID, IgnorarParaID), 0) > 0;
        }

        public Processo ObterProcesso(int ProcessoID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterProcesso(SQLBuilder, ProcessoID));
            return new ProcessoFiller(DP).ObterObjetoPopulado();

        }

        public ParteDeProcesso[] ObterPartesDoProcesso(int ProcessoID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterPartesDoProcesso(SQLBuilder, ProcessoID));
            return new ParteFiller(DP).ObterListaPopulada();

        }

        public Audiencia[] ObterAudienciasDoProcesso(int ProcessoID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterAudienciasDoProcesso(SQLBuilder, ProcessoID));
            return new AudienciaFiller(DP).ObterListaPopulada();
        }

        public PedidoDeProcesso[] ObterPedidosDoProcesso(int ProcessoID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterPedidosDoProcesso(SQLBuilder, ProcessoID));
            return new PedidoFiller(DP).ObterListaPopulada();

        }

        public ProcessoRef ObterProcessoRef(int ProcessoID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterProcessoRef(SQLBuilder, ProcessoID));
            return new ProcessoRefFiller(DP).ObterObjetoPopulado();

        }

        public ProcessoRef ObterProcessoRefPeloArquivo(int ArquivoID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterProcessoRefPeloArquivo(SQLBuilder, ArquivoID));
            return new ProcessoRefFiller(DP).ObterObjetoPopulado();
        }

        public RetOk ExcluirPartesOrfans(int ProcessoID, int[] IDsMantidos)
        {
            if (IDsMantidos.Length == 0) return new RetOk();
            return BDConector.ExecutarSQL(SQLProvJuridico.ExcluirPartesOrfans(ProcessoID, IDsMantidos));

        }

        public RetOk ExcluirPedidosOrfaos(int ProcessoID, int[] IDsMantidos)
        {
            if (IDsMantidos.Length == 0) return new RetOk();
            return BDConector.ExecutarSQL(SQLProvJuridico.ExcluirPedidosOrfaos(ProcessoID, IDsMantidos));
        }

        public RetOk ExcluirAudienciasOrfans(int ProcessoID, int[] IDsMantidos)
        {
            if (IDsMantidos.Length == 0) return new RetOk();
            return BDConector.ExecutarSQL(SQLProvJuridico.ExcluirAudienciasOrfans(ProcessoID, IDsMantidos));
        }

        public ProcessoDeListagem[] ObterProcesosDeListagem(int ClienteID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterProcesosDeListagem(SQLBuilder, ClienteID));
            return new ProcessoDeListagemFiller(DP).ObterListaPopulada();

        }

        public ParteDeProcesso[] ObterTodasAsPartesDeProcessoDoCliente(int ClienteID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterTodasAsPartesDeProcessoDoCliente(SQLBuilder, ClienteID));
            return new ParteFiller(DP).ObterListaPopulada();

        }

        public Status[] StatusDoCliente(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterStatusDoCliente(SQLBuilder, ClienteID));
            return new StatusFiller(DP).ObterListaPopulada();
        }

        public RetOk SalvarStatus(Status Status)
        {
            return Salvar(new StatusSaverSet(Status)).ToRetOk();
        }

        public Status ObterStatus(int StatusID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterStatus(SQLBuilder, StatusID));
            return new StatusFiller(DP).ObterObjetoPopulado();
        }

        public RetOk ExcluirStatus(int StatusID)
        {
            return BDConector.ExecutarSQL(SQLProvJuridico.ExcluirStatus(StatusID));
        }

        public Tipo[] ObterTiposDoCliente(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterTiposDoCliente(SQLBuilder, ClienteID));
            return new TipoFiller(DP).ObterListaPopulada();
        }

        public Tipo ObterTipo(int TipoID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvJuridico.ObterTipo(SQLBuilder, TipoID));
            return new TipoFiller(DP).ObterObjetoPopulado();
        }

        public RetOk SalvarTipo(Tipo Tipo)
        {
            return Salvar(new TipoSaverSet(Tipo)).ToRetOk();
        }

        public RetOk ExcluirTipo(int TipoID)
        {
            return BDConector.ExecutarSQL(SQLProvJuridico.ExcluirTipo(TipoID));
        }

        public bool ChecarSeExiste(string Numero, int ClienteID)
        {
            return BDConector.ObterFlag<long>(SQLProvJuridico.ChecarSeExiste(Numero, ClienteID), 0) > 0;
        }
    }
}
