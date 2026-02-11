using Pnukee.ERP.Core.BackEnd.Kernel;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Juridico.Data;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Apps;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;
using Serilog;

namespace Pnukee.ERP.ErpMec.Juridico.Aplicacao
{

    public class JuridicoService : ServiceBase<JuridicoDSvc, ISistema>, IOperadoresSource
    {
        private readonly Dictionary<int, IOperador[]> _OperadoresCache = new();
        public JuridicoService(ISistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of ServiceBase<JuridicoDSvc,Sistema>

        protected override JuridicoDSvc ObterDataLayer(IConectores Conectores, ILogger Logger)
        {
            return new JuridicoDSvc(Conectores, Logger);
        }

        #endregion

        public NaturezaJuridica[] ObterNaturezasJuridicasDoCliente(int ClienteID)
        {


            return Data.ObterNaturezasJuridicasDoCliente(ClienteID);


        }

        #region Natureza Jurídica

        public RetOk SalvarNaturezaJuridica(NaturezaJuridica NaturezaJuridica)
        {
            return Data.SalvarNaturezaJuridica(NaturezaJuridica);
        }

        public NaturezaJuridica ObterNaturezaJuridica(int RegistroID)
        {
            if (RegistroID == 0) return null;
            return Data.ObterNaturezaJuridica(RegistroID);
        }

        public RetOk ExcluirNaturezaJuridica(int RegistroID)
        {
            return Data.ExclirNaturezaJuridica(RegistroID);
        }

        public Unidade[] ObterUnidadesDoCliente(int ClienteID)
        {
            return Data.ObterUnidadesDoCliente(ClienteID);
        }

        #endregion

        #region Unidade

        public Unidade ObterUnidade(int UnidadeID)
        {
            if (UnidadeID == 0) return null;
            return Data.ObterUnidade(UnidadeID);
        }

        public RetOk SalvarUnidade(Unidade Unidade)
        {
            return Data.SalvarUnidade(Unidade);
        }

        public RetOk ExcluirUnidade(int UnidadeID)
        {
            return Data.ExcluirUnidade(UnidadeID);
        }

        #endregion

        #region Probabilidades

        public Probabilidade[] ObterProbabilidadesDoCliente(int ClienteID)
        {
            return Data.ObterProbabilidadesDoCliente(ClienteID);
        }

        public Probabilidade ObterProbabilidade(int ProbID)
        {
            if (ProbID == 0) return null;
            return Data.ObterProbabilidade(ProbID);
        }

        public RetOk SalvarProbabilidade(Probabilidade Probabilidade)
        {
            return Data.SalvarProbablilidade(Probabilidade);
        }

        public RetOk ExcluirProbabilidade(int ProbabilidadeID)
        {
            return Data.ExcluirProbabilidade(ProbabilidadeID);
        }

        #endregion

        public ResultadoProcessual[] ObterResultadosProcessuaisDoCliente(int ClienteID)
        {
            return Data.ObterResultadosProcessuaisDoCliente(ClienteID);
        }

        public ResultadoProcessual ObterResultadoProcessual(int ResultadoProcessualID)
        {
            if (ResultadoProcessualID == 0) return null;
            return Data.ObteResultadoProcessual(ResultadoProcessualID);
        }

        public RetOk SalvarResultadoProcessual(ResultadoProcessual ResultadoProcessual)
        {
            return Data.SalvarResultadoProcessual(ResultadoProcessual);
        }

        public RetOk ExcluirResultadoProcessual(int ResultadoProcessualID)
        {
            return Data.ExcluirResultadoProcessual(ResultadoProcessualID);
        }

        public EspacoEmDisco ObterEspacoUtilizado(int ClienteID)
        {
            var Configs = this.ObterConfigsDoCliente(ClienteID);
            return Data.ObterEspacoUtilizado(ClienteID, Configs.EspacoEmDiscoContratado);

        }

        public JuridicoConfigs ObterConfigsDoCliente(int ClienteID)
        {
            return Data.ObterConfigsDoCliente(ClienteID);
        }

        public RetOk RegistrarArquivo(RegistroDeArquivo Arquivo)
        {
            return Data.RegistrarArquivo(Arquivo);
        }

        public ArquivoInfo ObterArquivoInfoPeloID(int ArquivoID)
        {
            return Data.ObterArquivoInfoPeloID(ArquivoID);
        }

        public RetOk ExcluirRegistroDeArquivo(int ArquivoID)
        {
            return Data.ExcluirRegistroDeArquivo(ArquivoID);
        }

        public void ExcluirArquivosNosStoragesAsync(ArquivoInfo Arquivo)
        {
            if (Arquivo.CloudFilename.IsNullOrEmpty())
            {
                this.Log.ToWarning($"Não foi fornecido o cloudfilename para exclusão do arquivo {Arquivo.RegistroID}");
                return;
            }
            Task.Run(() =>
            {
                Sistema.Storage.ExcluirArquivo(Arquivo);
            });


        }

        public RetornoDeOperacao<Processo> CriarProcesso(Processo Processo, string[] ArquivosCodes)
        {

            if (Processo.RegistroID > 0)
            {
                throw new InvalidOperationException("Este Método é apenas para criação de novos processos. Para atualizar um processo existente utilize o método AtualizarProcesso");
            }

            using var Trans = this.ObterBDConector().IniciarTransacao();

            Log.AddVar("Processo", Processo).ToDebug($"Criado o registro do processo.");
            var RetProc = Data.SalvarProcesso(Processo);
            if (!RetProc)
            {
                Log.AddVar("Processo", Processo).ToError(RetProc.Exception);
                Trans.Cancelar();
                return RetProc.ToRetornoDeOperacaoException<Processo>();
            }

            if (Processo.Audiencias.SafeCount() > 0)
            {
                Log.ToDebug($"Salvando audiências do processo.");
                foreach (var Audiencia in Processo.Audiencias)
                {
                    Audiencia.Comarca = Processo.Comarca.PCase();
                    Audiencia.ProcessoID = Processo.RegistroID;

                    var RetAudiencia = Data.SalvarAudiencia(Audiencia);
                    if (!RetAudiencia)
                    {
                        Log
                            .AddVar("Processo", Processo)
                            .AddVar("Audiência", Audiencia)
                            .ToError(RetAudiencia.Exception);

                        Trans.Cancelar();
                        return RetAudiencia.ToRetornoDeOperacaoException<Processo>();
                    }
                }

            }

            Log.AddVar("ProcessoID", Processo.RegistroID).ToDebug($"Salvando as partes do processo.");
            foreach (var Parte in Processo.Partes)
            {
                Parte.ProcessoID = Processo.RegistroID;

                var RetParte = Data.SalvarParte(Parte);
                if (!RetParte)
                {
                    Log
                        .AddVar("Processo", Processo)
                        .AddVar("Parte", Parte)
                        .ToError(RetParte.Exception);
                    Trans.Cancelar();
                    return RetParte.ToRetornoDeOperacaoException<Processo>();
                }
            }

            if (Processo.Pedidos.SafeCount() > 0)
            {
                Log.AddVar("ProcessoID", Processo.RegistroID).ToDebug($"Salvando os pedidos do processo.");
                foreach (var Pedido in Processo.Pedidos)
                {
                    Pedido.ProcessoID = Processo.RegistroID;

                    var RetPedido = Data.SalvarPedido(Pedido);
                    if (!RetPedido)
                    {
                        Log
                            .AddVar("Processo", Processo)
                            .AddVar("Parte", Pedido)
                            .ToError(RetPedido.Exception);

                        Trans.Cancelar();
                        return RetPedido.ToRetornoDeOperacaoException<Processo>();
                    }
                }
            }

            if (ArquivosCodes.SafeCount() > 0)
            {
                Log.AddVar("ProcessoID", Processo.RegistroID).ToDebug($"Tratando os arquivos do processo.");
                var ArquivosIDs = ArquivosCodes.Select(x =>
                {
                    var sID = x.SomenteNumeros();
                    if (sID.IsNumeric())
                    {
                        return Convert.ToInt32(sID);
                    }

                    return 0;
                }).Where(x => x > 0).ToArray();


                var RetArquivosMap = Data.MapearDeArquivos(Processo.RegistroID, ArquivosIDs);
                if (!RetArquivosMap)
                {
                    Log
                        .AddVar("Processo", Processo)
                        .AddVar("ArquivosIDs", ArquivosIDs)
                        .AddVar("ArquivosCodes", ArquivosCodes)
                        .ToError(RetArquivosMap.Exception, $"Ocorreu erro criando o mapa de arquivos=>Processo");
                    Trans.Cancelar();
                    return RetArquivosMap.ToRetornoDeOperacaoException<Processo>();
                }

                var RetFiles = Data.RemoverExpiracaoDosArquivos(ArquivosIDs);
                if (!RetFiles)
                {

                    Log
                        .AddVar("Processo", Processo)
                        .AddVar("ArquivosIDs", ArquivosIDs)
                        .AddVar("ArquivosCodes", ArquivosCodes)
                        .ToError(RetArquivosMap.Exception, $"Ocorreu erro removendo a expiração dos arquivos");

                    Trans.Cancelar();
                    return RetArquivosMap.ToRetornoDeOperacaoException<Processo>();
                }

            }

            Log.AddVar("Processo", Processo).ToInformation($"Criado o registro do processo #{Processo.RegistroID}.");

            Trans.Confirmar();
            return new RetornoDeOperacao<Processo>(Processo);
        }

        #region Implementation of IOperadoresSource

        public IOperador[] ObterOperadores(int ClienteID, bool IgnorarCache = false)
        {

            if (!_OperadoresCache.ContainsKey(ClienteID) || IgnorarCache)
            {
                var APP = Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>();
                _OperadoresCache.Add(ClienteID, APP.ObterOperadoresDoCliente(ClienteID));
            }

            return _OperadoresCache[ClienteID];

        }

        public IOperador ObterOperador(int OperadorID, int ClienteID)
        {
            return ObterOperadores(ClienteID).FirstOrDefault(x => x.RegistroID.Equals(OperadorID), new OperadorIndefinido() { RegistroID = OperadorID });
        }

        public RetOk MapearArquivo(int ProcessoID, int ArquivoID)
        {

            using var Trans = this.ObterBDConector().IniciarTransacao();

            var RetArquivosMap = Data.MapearDeArquivos(ProcessoID, new[] { ArquivoID });
            if (!RetArquivosMap)
            {
                Log
                    .AddVar("ProcessoID", ProcessoID)
                    .AddVar("ArquivoID", ArquivoID)
                    .ToError(RetArquivosMap.Exception, $"Ocorreu erro criando o mapa de arquivo=>Processo");
                Trans.Cancelar();
                return RetArquivosMap;
            }

            var RetFiles = Data.RemoverExpiracaoDosArquivos(new[] { ArquivoID });
            if (!RetFiles)
            {

                Log
                    .AddVar("ProcessoID", ProcessoID)
                    .AddVar("ArquivosIDs", ArquivoID)
                    .ToError(RetArquivosMap.Exception, $"Ocorreu erro removendo a expiração dos arquivos");
                Trans.Cancelar();
                return RetFiles;
            }

            Trans.Confirmar();
            return new RetOk();
        }

        private class OperadorIndefinido : IOperador
        {
            public OperadorIndefinido()
            {
                this.Nome = "Não Disponível";
            }
            public int RegistroID { get; internal set; }
            public string Nome { get; internal set; }
        }

        #endregion

        public ArquivoInfo[] ObterArquivosDoProcesso(int ProcessoID)
        {
            return Data.ObterArquivosInfoDoProcesso(ProcessoID);
        }


        public bool ChecarProcessoExistePeloNumero(string ProcessoNumero, int ClienteID, int IgnorarParaID)
        {
            return Data.ChecarProcessoExistePeloNumero(ProcessoNumero.Trim().Replace(" ", ""), ClienteID, IgnorarParaID);
        }

        public Processo ObterProcesso(int ProcessoID)
        {

            return Data.ObterProcesso(ProcessoID);

        }

        public ParteDeProcesso[] ObterPartesDoProcesso(int ProcessoID)
        {
            return Data.ObterPartesDoProcesso(ProcessoID);
        }

        public Audiencia[] ObterAudienciasDoProcesso(int ProcessoID)
        {
            return Data.ObterAudienciasDoProcesso(ProcessoID);
        }

        public PedidoDeProcesso[] ObterPedidosDoProcesso(int ProcessoID)
        {
            return Data.ObterPedidosDoProcesso(ProcessoID);
        }

        public ProcessoRef ObterProcessoRef(int ProcessoID)
        {
            return Data.ObterProcessoRef(ProcessoID);
        }

        public ProcessoRef ObterProcessoRefPeloArquivo(int ArquivoID)
        {
            return Data.ObterProcessoRefPeloArquivo(ArquivoID);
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

        public RetOk SalvarProcesso(Processo Processo)
        {
            return Data.SalvarProcesso(Processo);
        }

        public RetOk SalvarPartes(Processo Processo)
        {

            using var Trans = ObterBDConector().IniciarTransacao();

            var IDsMantidos = Processo.Partes.Where(x => x.RegistroID > 0).Select(x => x.RegistroID).ToArray();
            var RetDel = Data.ExcluirPartesOrfans(Processo.RegistroID, IDsMantidos);
            if (!RetDel)
            {
                Trans.Cancelar();
                Log.AddVar("Processo", Processo).ToError(RetDel.Exception, $"Ocorreu um erro excluindo partes orfãs do processo #{Processo.RegistroID:RegistroID}");
                return RetDel;
            }


            foreach (var Parte in Processo.Partes)
            {
                Parte.ProcessoID = Processo.RegistroID;
                var RetSalva = Data.SalvarParte(Parte);
                if (!RetSalva)
                {
                    Trans.Cancelar();
                    Log
                        .AddVar("Processo", Processo)
                        .AddVar("Parte", Parte)
                        .ToError(RetSalva.Exception, $"Ocorreu um erro salvando a parte do processo #{Processo.RegistroID:RegistroID}");
                    return RetSalva;
                }
            }

            Trans.Confirmar();
            Log.ToDebug($"Partes Salvas do Processo #{Processo.RegistroID:RegistroID}");
            return new RetOk();
        }

        public RetOk SalvarPedidos(Processo Processo)
        {

            using var Trans = ObterBDConector().IniciarTransacao();

            var IDsMantidos = Processo.Pedidos.Where(x => x.RegistroID > 0).Select(x => x.RegistroID).ToArray();
            var RetDel = Data.ExcluirPedidosOrfaos(Processo.RegistroID, IDsMantidos);
            if (!RetDel)
            {
                Trans.Cancelar();
                Log.AddVar("Processo", Processo).ToError(RetDel.Exception, $"Ocorreu um erro excluindo pedidos orfãos do processo #{Processo.RegistroID:RegistroID}");
                return RetDel;
            }


            foreach (var Pedido in Processo.Pedidos)
            {
                Pedido.ProcessoID = Processo.RegistroID;
                var RetSalva = Data.SalvarPedido(Pedido);
                if (!RetSalva)
                {
                    Trans.Cancelar();
                    Log
                        .AddVar("Processo", Processo)
                        .AddVar("Pedido", Pedido)
                        .ToError(RetSalva.Exception, $"Ocorreu um erro salvando o pedido do processo #{Processo.RegistroID:RegistroID}");
                    return RetSalva;
                }
            }

            Trans.Confirmar();
            Log.ToDebug($"Pedidos salvos do Processo #{Processo.RegistroID:RegistroID}");
            return new RetOk();

        }

        public RetOk SalvarAudiencias(Processo Processo)
        {

            using var Trans = ObterBDConector().IniciarTransacao();

            var IDsMantidos = Processo.Audiencias.Where(x => x.RegistroID > 0).Select(x => x.RegistroID).ToArray();
            var RetDel = Data.ExcluirAudienciasOrfans(Processo.RegistroID, IDsMantidos);
            if (!RetDel)
            {
                Trans.Cancelar();
                Log.AddVar("Processo", Processo).ToError(RetDel.Exception, $"Ocorreu um erro excluindo audiencias orfãs do processo #{Processo.RegistroID:RegistroID}");
                return RetDel;
            }


            foreach (var Audiencia in Processo.Audiencias)
            {
                Audiencia.ProcessoID = Processo.RegistroID;
                var RetSalva = Data.SalvarAudiencia(Audiencia);
                if (!RetSalva)
                {
                    Trans.Cancelar();
                    Log
                        .AddVar("Processo", Processo)
                        .AddVar("Audiencia", Audiencia)
                        .ToError(RetSalva.Exception, $"Ocorreu um erro salvando a audiência do processo #{Processo.RegistroID:RegistroID}");
                    return RetSalva;
                }
            }

            Trans.Confirmar();
            Log.ToDebug($"Audiencias salvas do Processo #{Processo.RegistroID:RegistroID}");
            return new RetOk();
        }

        public ProcessoDeListagem[] ObterProcessosDeListagem(int ClienteID)
        {

            using var BDCn = ObterBDConector().Conectar();
            var Procs = Data.ObterProcesosDeListagem(ClienteID);
            if (Procs.Length == 0) return Procs;

            var TodasAsPartes = Data.ObterTodasAsPartesDeProcessoDoCliente(ClienteID);
            Procs.ForIn(x => x.Partes = TodasAsPartes.Where(y => y.ProcessoID.Equals(x.RegistroID)).ToArray());

            return Procs;
        }

        #region Status

        public Status[] ObterStatusDoCliente(int ClienteID)
        {
            return Data.StatusDoCliente(ClienteID);
        }

        public RetOk SalvarStatus(Status Status)
        {
            return Data.SalvarStatus(Status);
        }

        #endregion

        public Status ObterStatus(int StatusID)
        {
            if (StatusID == 0) return null;
            return Data.ObterStatus(StatusID);
        }

        public RetOk ExcluirStatus(int StatusID)
        {
            return Data.ExcluirStatus(StatusID);
        }

        public Tipo[] ObterTiposDoCliente(int ClienteID)
        {
            return Data.ObterTiposDoCliente(ClienteID);
        }

        public Tipo ObterTipo(int TipoID)
        {
            if (TipoID == 0) return null;
            return Data.ObterTipo(TipoID);
        }

        public RetOk SalvarTipo(Tipo Tipo)
        {
            return Data.SalvarTipo(Tipo);
        }

        public RetOk ExcluirTipo(int TipoID)
        {
            return Data.ExcluirTipo(TipoID);
        }

        public bool ChecarSeExiste(string Numero, int ClienteID)
        {
            return Data.ChecarSeExiste(Numero, ClienteID);
        }
    }


}
