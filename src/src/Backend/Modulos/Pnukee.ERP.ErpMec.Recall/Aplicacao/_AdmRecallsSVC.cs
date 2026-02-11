using Microsoft.AspNetCore.Http;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Locais;

namespace Pnukee.ERP.ErpMec.Recall.Aplicacao
{
    internal partial class RecallService
    {
        public DTOs.Recall[] ObterRecallsDoCliente(int ClienteID)
        {
            return Data.ObterRecallsDoCliente(ClienteID);

        }

        public RetornoDeOperacao<DTOs.Recall> SalvarRecall(DTOs.Recall Recall, string[] ArquivosCodes)
        {
            using var Trans = this.ObterBDConector().IniciarTransacao();

            var EhNovo = Recall.RegistroID == 0;

            if (EhNovo)
            {
                Log.AddVar("Recall", Recall).ToDebug($"Criado o registro do recall.");
            } else
            {
                Log.AddVar("Recall", Recall).ToDebug($"Salvado os dados do recall.");
            }

            var RetProc = Data.SalvarRecall(Recall);
            if (!RetProc)
            {
                Log.AddVar("Recall", Recall).ToError(RetProc.Exception);
                Trans.Cancelar();
                return RetProc.ToRetornoDeOperacaoException<DTOs.Recall>();
            }


            if (ArquivosCodes.SafeCount() > 0)
            {
                Log.AddVar("RecallID", Recall.RegistroID).ToDebug($"Tratando os arquivos do recall.");
                var ArquivosIDs = ArquivosCodes.Select(x =>
                {
                    var sID = x.SomenteNumeros();
                    if (sID.IsNumeric())
                    {
                        return Convert.ToInt32(sID);
                    }

                    return 0;
                }).Where(x => x > 0).ToArray();


                var RetArquivosMap = Data.MapearDeArquivos(Recall.RegistroID, ArquivosIDs);
                if (!RetArquivosMap)
                {
                    Log
                        .AddVar("Recall", Recall)
                        .AddVar("ArquivosIDs", ArquivosIDs)
                        .AddVar("ArquivosCodes", ArquivosCodes)
                        .ToError(RetArquivosMap.Exception, $"Ocorreu erro criando o mapa de arquivos=>Recall");
                    Trans.Cancelar();
                    return RetArquivosMap.ToRetornoDeOperacaoException<DTOs.Recall>();
                }

                var RetFiles = Data.RemoverExpiracaoDosArquivos(ArquivosIDs);
                if (!RetFiles)
                {

                    Log
                        .AddVar("Recall", Recall)
                        .AddVar("ArquivosIDs", ArquivosIDs)
                        .AddVar("ArquivosCodes", ArquivosCodes)
                        .ToError(RetArquivosMap.Exception, $"Ocorreu erro removendo a expiração dos arquivos");

                    Trans.Cancelar();
                    return RetArquivosMap.ToRetornoDeOperacaoException<DTOs.Recall>();
                }

            }

            if (EhNovo)
            {
                Log.AddVar("Recall", Recall).ToInformation($"Criado o registro do recall #{Recall.RegistroID}.");
            } else
            {
                Log.AddVar("Recall", Recall).ToInformation($"O registro do recall #{Recall.RegistroID} foi salvo com sucesso.");
            }


            Trans.Confirmar();
            return new RetornoDeOperacao<DTOs.Recall>(Recall);


        }

        public StatusDeListaDeRecall ObterStatusDaListaDeRecall(RecallIdent Recall)
        {
            return Data.ObterStatusDaListaDeRecal(Recall);

        }

        public RetornoDeOperacao<ListaDeRecall> RegistrarListaDoRecall(RecallIdent Recall, IFormFile Arquivo, int OperadorID, SalvarArquivoDelegate FuncSalvarArquivo)
        {
            using var Trans = IniciaTransacao();

            var StatusAtual = ObterStatusDaListaDeRecall(Recall);
            var RetStatus = this.ValidarStatusParaCriacaoDeLista(StatusAtual);
            if (!RetStatus)
            {
                Trans.Cancelar();
                return RetStatus.ToRetornoDeOperacaoException<ListaDeRecall>();
            }

            var RetSalvarArquivo = FuncSalvarArquivo(Recall, Arquivo, OperadorID);
            if (!RetSalvarArquivo)
            {
                Trans.Cancelar();
                return RetSalvarArquivo.To<ListaDeRecall>();
            }

            var RetDel = Data.ExcluirListaAtual(Recall);
            if (!RetDel)
            {
                Trans.Cancelar();
                return RetDel.ToRetornoDeOperacaoException<ListaDeRecall>();
            }


            var Lista = new ListaDeRecall()
            {
                DataCadastro = DateTime.Now,
                RefIDs =
                {
                    RecallID = Recall.RegistroID,
                    OperadorID = OperadorID,
                    ArquivoID = RetSalvarArquivo.Retorno.RegistroID
                },
                Status = StatusDeListaDeRecall.CRIANDO,

            };

            var Ret = Data.CriarListaDeRecall(Lista);
            if (!Ret)
            {
                Trans.Cancelar();
            } else
            {
                Trans.Confirmar();
            }

            return Ret;
        }

        private RetOk ValidarStatusParaCriacaoDeLista(StatusDeListaDeRecall StatusAtual)
        {
            switch (StatusAtual)
            {
                case StatusDeListaDeRecall.CRIANDO:
                    return new RetOk(new UIERPException("Uma lista para o recall já está sendo gerada", "Uma lista para o recall já está sendo gerada", ErrorCodes.EXCLUIR_LISTA_GERANDO, true));
                case StatusDeListaDeRecall.GERADA:
                    return new RetOk(new UIERPException("Já existe uma lista gerada para este recall", "Já existe uma lista gerada para este recall", ErrorCodes.LISTA_INICIADA, true));
                case StatusDeListaDeRecall.INDEFINIDA:
                case StatusDeListaDeRecall.ERRO:
                    return new RetOk();
                default:
                    return new RetOk(new UIERPException("Já existe uma lista gerada para este recall", "Já existe uma lista gerada para este recall", ErrorCodes.LISTA_INICIADA, true));
            }

        }

        public void InvalidarLista(ListaDeRecall Lista)
        {
            Data.InvalidarLista(Lista.RegistroID);
            Data.ExpirarArquivo(Lista.RefIDs.ArquivoID);
        }

        public RetOk SalvarVeiculosDaLista(RecallIdent Recall, ListaDeRecallAgregada Lista, int OperadorID)
        {

            var StatusManager = new StatusManager(this, Sistema.ObterLogManager());

            using var Trans = IniciaTransacao();

            foreach (var Veiculo in Lista.Veiculos)
            {
                Veiculo.RefIDs.ListaID = Lista.RegistroID;
                Veiculo.RefIDs.RecallID = Recall.RegistroID;
                var Ret = Data.SalvarVeiculo(Veiculo);
                if (!Ret)
                {
                    Trans.Cancelar();
                    Log
                        .AddVar("Veiculo", Veiculo)
                        .AddVar("ListaID", Lista.RegistroID)
                        .ToError(Ret.Exception, $"Ocorreu um erro registrando um veículo");
                    return Ret;
                }


                var RetStatus = StatusManager.AlterarStatusDoVeiculo(Veiculo, Veiculo.Status, OperadorID);
                if (!RetStatus)
                {
                    Trans.Cancelar();
                    return RetStatus;
                }

                if (Veiculo.Proprietarios.SafeCount() > 0)
                {
                    foreach (var Proprietario in Veiculo.Proprietarios)
                    {
                        Proprietario.RefIDs.VeiculoID = Veiculo.RegistroID;
                        var PropRet = this.SalvarProprietario(Proprietario, OperadorID);
                        if (!PropRet)
                        {
                            Trans.Cancelar();
                            Log
                                .AddVar("Veiculo", Veiculo)
                                .AddVar("Proprietario", Proprietario)
                                .AddVar("ListaID", Lista.RegistroID)
                                .ToError(PropRet.Exception, $"Ocorreu um erro registrando o proprietário do veículo: #{Proprietario.RefIDs.VeiculoID:VeículoID}");

                            return PropRet;
                        }


                    }


                }


            }

            Trans.Confirmar();

            return new RetOk();

        }

        public ListaDeRecallAgregada ObterListaDeRecallAgregada(RecallIdent Recall)
        {

            if (Recall is null) return null;

            var RecallDetalhado = Recall as DTOs.Recall;
            if (RecallDetalhado is null)
            {
                RecallDetalhado = Data.ObterRecall(Recall.RegistroID);
            }

            var Lista = Data.ObterListaDeRecall(Recall);
            if (Lista is null) return null;

            var ListaAgregada = new ListaDeRecallAgregada();
            ListaAgregada.Assign(Lista);

            Data.PopularListaDeRecallAgregada(ListaAgregada);
            ListaAgregada.Recall = RecallDetalhado;

            return ListaAgregada;

        }

        public AutorizacaoDeConvocacaoDeCidade[] ObterCidadesAutorizadasDaLista(int ListaID)
        {
            return Data.ObterCidadesAutorizadasDaLista(ListaID);
        }

        public RetOk SalvarAutorizacaoDaCidade(ListaDeRecall Lista, UF UF, string Cidade, int OperadorID)
        {
            var Autorizacao = new AutorizacaoDeConvocacaoDeCidade()
            {
                Cidade = Cidade,
                Data = DateTime.Now,
                RefIDs =
                {
                    ListaID = Lista.RegistroID,
                    OperadorID = OperadorID
                },
                UF = UF
            };

            return Data.SalvarAutorizacaoDaCidade(Autorizacao);


        }

        public Transacao[] ObterTransacoesDeConsultas(int ClienteID)
        {
            return Data.ObterTransacoesDeConsultas(ClienteID);

        }

        public Transacao[] ObterTransacoesDePgtosDeConsultas(int ClienteID)
        {
            return Data.ObterTransacoesDePgtosDeConsultas(ClienteID);
        }
    }
}
