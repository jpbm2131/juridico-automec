using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.Aplicacao;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;
using Serilog;

namespace Pnukee.ERP.ErpMec.Recall.Code
{
    internal class StatusManager
    {
        private readonly RecallService _Service;

        public StatusManager(RecallService Service, ILoggerManager LogManager)
        {
            this.Log = LogManager.IniciarContexto("StatusManager").CriarLogger();
            _Service = Service;
        }

        public ILogger Log { get; set; }


        public RetOk AlterarStatusDaLista(ListaDeRecallAgregada Lista, StatusDeListaDeRecall Status, int OperadorID = 0, string Observacoes = null)
        {
            return AlterarStatusDoObjeto(Lista, Status, 0, Observacoes, () =>
            {
                Lista.Status = Status;
            });

        }


        public RetOk AlterarStatusDeProprietario(Proprietario Proprietario, StatusDeProprietario Status, int OperadorID = 0, string Observacoes = null)
        {
            if (Proprietario.Status == Status && Status != StatusDeProprietario.LISTADO)
            {
                Log.AddVar("ProprietarioID", Proprietario.RegistroID)
                    .AddVar("Status", Status)
                    .Verbose("O status do proprietário não teve alteração.");
            }


            switch (Status)
            {
                case StatusDeProprietario.LISTADO:
                    //Quer dizer que o Proprietário é novo e só procisa gravar o Log
                    Log.AddVar("ProprietarioID", Proprietario.RegistroID)
                        .AddVar("Status", Status)
                        .Verbose("Registrando apenas o log inicial do proprietário.");
                    return this.LogarMudancaDeStatus(ObterRegistroDeLog(Proprietario, Status, Observacoes), OperadorID);
                case StatusDeProprietario.PROCURANDO:
                    break;
                case StatusDeProprietario.INDICADO:
                    break;
                case StatusDeProprietario.DESCARTADO:
                    var RetFones = this.ObterTelefonesNaoContatados(Proprietario, OperadorID, "Contato efetuado por outro telefone");
                    foreach (var Fone in RetFones)
                    {
                        var Ret = this.AlterarStatusDoTelefone(Fone, StatusDeTelefoneDeProprietario.DESCARTADO, OperadorID, Observacoes);
                        if (!Ret)
                        {

                            Log.AddVar("Telefone", Fone)
                                .AddVar("ProprietarioID", Proprietario.RegistroID).ToError(Ret.Exception, $"Invalidando telefone pendente.");
                            return Ret;
                        };
                    }

                    break;
                case StatusDeProprietario.CONFIRMADO:
                    var RetFones1 = this.ObterTelefonesNaoContatados(Proprietario, OperadorID, "Contato efetuado por outro telefone");
                    foreach (var Fone in RetFones1)
                    {
                        var Ret = this.AlterarStatusDoTelefone(Fone, StatusDeTelefoneDeProprietario.DESCARTADO, OperadorID, Observacoes);
                        if (!Ret)
                        {

                            Log.AddVar("Telefone", Fone)
                                .AddVar("ProprietarioID", Proprietario.RegistroID).ToError(Ret.Exception, $"Invalidando telefone pendente.");
                            return Ret;
                        };
                    }

                    break;
                case StatusDeProprietario.ATUALIZADO:
                    var RetFones2 = Proprietario.Contatos.Telefones.Where(x => x.Status == StatusDeTelefoneDeProprietario.LISTADO);
                    foreach (var Fone in RetFones2)
                    {
                        var Ret = this.AlterarStatusDoTelefone(Fone, StatusDeTelefoneDeProprietario.ATUALIZADO, OperadorID, Observacoes);
                        if (!Ret)
                        {

                            Log.AddVar("Telefone", Fone)
                                .AddVar("ProprietarioID", Proprietario.RegistroID).ToError(Ret.Exception, $"Invalidando telefone pendente.");
                            return Ret;
                        };
                    }

                    break;
                case StatusDeProprietario.NAO_LOCALIZADO:
                    var Fones = Proprietario.Contatos.Telefones.Where(x => x.Pendente);
                    foreach (RegistroDeTelefone Fone in Fones)
                    {
                        AlterarStatusDoTelefone(Fone, StatusDeTelefoneDeProprietario.DESCARTADO, OperadorID, Observacoes);
                    }
                    break;
                case StatusDeProprietario.BUSCA_AUTORIZADA:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Status), Status, null);
            }

            var CurStatus = Proprietario.Status;

            return AlterarStatusDoObjeto(Proprietario, Status, OperadorID, Observacoes, () =>
            {
                Proprietario.Status = Status;
                Log.ToInformation($"O status do proprietário #{Proprietario.RegistroID:ProprietarioID} foi alterado de {CurStatus:StatusAtual} para {Proprietario.Status:NovoStatus}.");
            });
        }

        private RetOk AlterarStatusDoObjeto(IObjetoIndexado Objeto, Enum Status, int OperadorID, string Observacoes, Action SetarStatus)
        {
            using var Trans = _Service.ObterBDConector().IniciarTransacao();


            var RetStatus = _Service.SalvarStatusDoObjeto(Objeto, Status);
            if (!RetStatus)
            {
                Trans.Cancelar();
                return RetStatus;
            }

            var RegistroDeLog = this.ObterRegistroDeLog(Objeto, Status, Observacoes);

            var RetLog = new RetOk();
            if (RegistroDeLog is not null)
            {
                RetLog = LogarMudancaDeStatus(RegistroDeLog, OperadorID);
            }

            if (!RetLog)
            {
                Trans.Cancelar();
            } else
            {
                Trans.Confirmar();
                SetarStatus();
            }



            return RetLog;


        }

        private RetOk LogarMudancaDeStatus(RegistroDeLog RegistroDeLog, int OperadorID)
        {
            RegistroDeLog.OperadorID = OperadorID;
            return _Service.RegistrarLog(RegistroDeLog);
        }

        #region Logs

        private RegistroDeLog ObterRegistroDeLog(IObjetoIndexado Objeto, Enum Status, string Observacoes)
        {

            return Objeto.GetType().Name switch
            {
                nameof(ListaDeRecall) => ObterRegistroDeLog((ListaDeRecall)Objeto, (StatusDeListaDeRecall)Status, Observacoes),
                nameof(ListaDeRecallAgregada) => ObterRegistroDeLog((ListaDeRecall)Objeto, (StatusDeListaDeRecall)Status, Observacoes),
                nameof(Veiculo) => ObterRegistroDeLog((Veiculo)Objeto, (StatusDeVeiculo)Status, Observacoes),
                nameof(Proprietario) => ObterRegistroDeLog((Proprietario)Objeto, (StatusDeProprietario)Status, Observacoes),
                nameof(ConvocacaoAgregada) => ObterRegistroDeLog((Convocacao)Objeto, (StatusDeConvocacao)Status, Observacoes),
                nameof(RegistroDeTelefone) => ObterRegistroDeLog((RegistroDeTelefone)Objeto, (StatusDeTelefoneDeProprietario)Status, Observacoes),
                nameof(Agendamento) => ObterRegistroDeLog((Agendamento)Objeto, (StatusDeAgendamento)Status, Observacoes),
                _ => throw new ArgumentOutOfRangeException(nameof(Objeto), Status, null)
            };
        }

        //!+ Log Convocação
        private RegistroDeLog ObterRegistroDeLog(Convocacao Convocacao, StatusDeConvocacao Status, string Observacoes)
        {
            string Msg = Status switch
            {
                StatusDeConvocacao.BUSCANDO_CONTATO => "Iniciado o processo de convocação do veículo",
                StatusDeConvocacao.CONVOCACAO_NAO_LOCALIZADA => "A convocação não foi localizada",
                StatusDeConvocacao.NAO_INICIADO => "A convocação ainda não foi iniciada",
                StatusDeConvocacao.AGENDADA => "Foi efetuando um agendamento para aplicação do recall",
                StatusDeConvocacao.NAO_CONCLUSIVEL => "Impossibilidade de convocação",
                StatusDeConvocacao.JA_EFETUADA_INTERNO => "O recall já foi feito (interno)",
                StatusDeConvocacao.JA_EFETUADA_EXTERNO => "O recall já foi feito (externo)",
                StatusDeConvocacao.SEM_INTERESSE => "O proprietário não tem intesse no recall",
                StatusDeConvocacao.RECALL_EFETUADO => "O recall foi efetuado",
                StatusDeConvocacao.VEICULO_FORA_CIRCULACAO => "O veículo está fora de circulação",
                _ => throw new ArgumentOutOfRangeException(nameof(Status), Status, null)
            };

            return new RegistroDeLog(LogSources.CONVOCACAO, Convocacao, Msg, (int)Status)
            {
                Observacoes = Observacoes
            };
        }

        //!+ Log Agendamento
        private RegistroDeLog ObterRegistroDeLog(Agendamento Agendamento, StatusDeAgendamento Status, string Observacoes)
        {
            string Msg = Status switch
            {
                StatusDeAgendamento.INDEFINIDO => "Não Definido",
                StatusDeAgendamento.AGENDADO => "O Recall foi agendado",
                StatusDeAgendamento.CONCLUIDO => "O Recall foi concluído",
                StatusDeAgendamento.CANCELADO => "O Recall foi canceldo",
                _ => throw new ArgumentOutOfRangeException(nameof(Status), Status, null)
            };

            return new RegistroDeLog(LogSources.AGENDAMENTO, Agendamento, Msg, (int)Status)
            {
                Observacoes = Observacoes
            };
        }

        //!+ Log Veículo
        private RegistroDeLog ObterRegistroDeLog(Veiculo Veiculo, StatusDeVeiculo Status, string Observacoes)
        {
            string Msg = Status switch
            {
                StatusDeVeiculo.LISTADO => "O veículo foi listado",
                StatusDeVeiculo.PENDENTE_CONVOCACAO => "O veículo foi autorizado para convocação",
                StatusDeVeiculo.EM_CONVOCACAO => "A convocação para o veículo foi iniciada",
                StatusDeVeiculo.AGENDADO => "O recall do veículo foi agendado",
                StatusDeVeiculo.NAO_LOCALIZADO => "Não foi possível efetuar contato com o proprietário",
                StatusDeVeiculo.RECALL_EFETUADO_INTERNO => "O recall ja foi feito (interno)",
                StatusDeVeiculo.RECALL_EFETUADO_EXTERNO => "O recall ja foi feito (externo)",
                StatusDeVeiculo.RECALL_IGNORADO => "O proprietário não tem interesse no recall",
                StatusDeVeiculo.FORA_CIRCULACAO => "O proprietário informou que o veículo está fora de circulação",
                StatusDeVeiculo.PROP_ATUALIZADO => "O proprietário do veículo foi atualizado",
                StatusDeVeiculo.PROP_ATUALIZADO_NULL => "Não foram encontrados dados sobre o proprietário atual do veículo",
                _ => throw new ArgumentOutOfRangeException(nameof(Status), Status, null)
            };

            return new RegistroDeLog(LogSources.VEICULO, Veiculo, Msg, (int)Status)
            {
                Observacoes = Observacoes
            };
        }

        //!+ Log Telefone
        private RegistroDeLog ObterRegistroDeLog(RegistroDeTelefone Telefone, StatusDeTelefoneDeProprietario Status, string Observacoes)
        {
            string Msg;

            switch (Status)
            {
                case StatusDeTelefoneDeProprietario.LISTADO:
                    Msg = "O proprietário foi cadastrado com base na lista da montadora";
                    break;
                case StatusDeTelefoneDeProprietario.PROPRIETARIO_CONTATADO:
                    Msg = "Houve sucesso no contato através deste telefone";
                    break;
                case StatusDeTelefoneDeProprietario.SEM_CONTATO:
                case StatusDeTelefoneDeProprietario.INVALIDO:
                    Msg = "Não houve sucesso no contato por este telefone";
                    break;
                case StatusDeTelefoneDeProprietario.DESCARTADO:
                    Msg = "O telefone foi descartado. Não há necessidade de contato por este telefone.";
                    break;
                case StatusDeTelefoneDeProprietario.INDICADO:
                    Msg = "O telefone foi indicado como do possível proprietário";
                    break;
                case StatusDeTelefoneDeProprietario.RETORNAR:
                    Msg = "O contato solicitou retorno posterior";
                    break;
                case StatusDeTelefoneDeProprietario.ATUALIZADO:
                    Msg = "O telefone foi obtido na atualização do proprietário";
                    break;
                case StatusDeTelefoneDeProprietario.NAO_PROPRIETARIO:
                    Msg = "O telefone não é do proprietário do veículo";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Status), Status, null);
            }

            return new RegistroDeLog(LogSources.TELEFONE, Telefone.RegistroID, Msg, (int)Status)
            {
                Observacoes = Observacoes
            };

        }

        //!+ Log Proprietário
        private RegistroDeLog ObterRegistroDeLog(Proprietario Proprietario, StatusDeProprietario Status, string Observacoes = null)
        {
            string Msg;

            switch (Status)
            {
                case StatusDeProprietario.LISTADO:
                    Msg = "O proprietário foi cadastrado com base na lista da montadora";
                    break;
                case StatusDeProprietario.PROCURANDO:
                    Msg = "Iniciada a convocação para este proprietário";
                    if (Proprietario.Status == StatusDeProprietario.ATUALIZADO)
                    {
                        Msg = "Efetuando busca do propríetário após a consulta do chassi";
                    }
                    break;
                case StatusDeProprietario.INDICADO:
                    Msg = "O proprietário foi indicado";
                    break;
                case StatusDeProprietario.DESCARTADO:
                    Msg = "Não ha necessidade de contato na convocação";
                    break;
                case StatusDeProprietario.CONFIRMADO:
                    Msg = "O telefone foi confirmado";
                    break;
                case StatusDeProprietario.ATUALIZADO:
                    Msg = "O proprietário foi atualizado.";
                    break;
                case StatusDeProprietario.NAO_LOCALIZADO:
                    Msg = "O proprietário não foi confirmado ou localizado.";
                    break;
                case StatusDeProprietario.BUSCA_AUTORIZADA:
                    Msg = "A busca pelo proprietário foi autorizada.";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Status), Status, null);
            }

            return new RegistroDeLog(LogSources.PROPRIETARIO, Proprietario.RegistroID, Msg, (int)Status)
            {
                Observacoes = Observacoes
            };

        }

        private RegistroDeLog ObterRegistroDeLog(ListaDeRecall Lista, StatusDeListaDeRecall Status, string Observacoes)
        {
            string Msg;

            switch (Status)
            {
                case StatusDeListaDeRecall.INDEFINIDA:
                case StatusDeListaDeRecall.CRIANDO:
                case StatusDeListaDeRecall.ERRO:
                    return null;
                case StatusDeListaDeRecall.GERADA:
                    Msg = "A lista foi gerada";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Status), Status, null);
            }

            return new RegistroDeLog(LogSources.LISTA, Lista, Msg, (int)Status)
            {
                Observacoes = Observacoes
            };
        }


        #endregion

        public RetOk AlterarStatusDoVeiculo(Veiculo Veiculo, StatusDeVeiculo Status, int OperadorID, string Observacoes = null)
        {

            if (Veiculo.Status == Status && Status != StatusDeVeiculo.LISTADO)
            {
                Log.AddVar("VeiculoID", Veiculo.RegistroID)
                    .AddVar("Status", Status)
                    .Verbose("O status do veiculo não teve alteração.");
            }


            switch (Status)
            {
                case StatusDeVeiculo.LISTADO:
                    //Quer dizer que o Proprietário é novo e só procisa gravar o Log
                    Log.AddVar("VeiculoID", Veiculo.RegistroID)
                        .AddVar("Status", Status)
                        .Verbose("Registrando apenas o log inicial do veículo.");
                    return this.LogarMudancaDeStatus(ObterRegistroDeLog(Veiculo, Status, Observacoes), OperadorID);
                case StatusDeVeiculo.PENDENTE_CONVOCACAO:

                    if (Veiculo.Proprietarios.SafeCount() > 0)
                    {
                        var Prop = Veiculo.Proprietarios.FirstOrDefault(x => x.Status == StatusDeProprietario.LISTADO);
                        if (Prop is not null)
                        {
                            AlterarStatusDeProprietario(Prop, StatusDeProprietario.BUSCA_AUTORIZADA, OperadorID);
                        }
                    }
                    break;
                case StatusDeVeiculo.EM_CONVOCACAO:
                    break;
                case StatusDeVeiculo.AGENDADO:
                    var Props = Veiculo.Proprietarios;
                    foreach (Proprietario Prop in Props)
                    {
                        if (Prop.Contatos.Telefones.Any(x => x.Status == StatusDeTelefoneDeProprietario.PROPRIETARIO_CONTATADO))
                        {
                            AlterarStatusDeProprietario(Prop, StatusDeProprietario.CONFIRMADO);
                        } else
                        {
                            if (Prop.RequerBusca)
                            {
                                AlterarStatusDeProprietario(Prop, StatusDeProprietario.DESCARTADO);
                            }
                        }

                    }
                    break;
                case StatusDeVeiculo.NAO_LOCALIZADO:
                    var PropBuscando = Veiculo.Proprietarios.Where(x => x.RequerBusca);
                    foreach (Proprietario Prop in PropBuscando)
                    {
                        AlterarStatusDeProprietario(Prop, StatusDeProprietario.NAO_LOCALIZADO, OperadorID, Observacoes);
                    }
                    break;
                case StatusDeVeiculo.RECALL_EFETUADO_INTERNO:
                case StatusDeVeiculo.RECALL_EFETUADO_EXTERNO:
                case StatusDeVeiculo.RECALL_IGNORADO:
                case StatusDeVeiculo.FORA_CIRCULACAO:

                    foreach (Proprietario Prop in Veiculo.Proprietarios)
                    {
                        RetOk RetProp = null;

                        if (Prop.Contatos.Telefones.Any(x => x.Status == StatusDeTelefoneDeProprietario.PROPRIETARIO_CONTATADO))
                        {
                            RetProp = AlterarStatusDeProprietario(Prop, StatusDeProprietario.CONFIRMADO, OperadorID, Observacoes);
                        } else
                        {
                            RetProp = AlterarStatusDeProprietario(Prop, StatusDeProprietario.DESCARTADO, OperadorID, Observacoes);
                        }

                        if (!RetProp)
                        {
                            Log.AddVar("VeiculoID", Veiculo.RegistroID)
                                .AddVar("Proprietário", Prop).ToError(RetProp.Exception, $"Ocorreu um erro alterando o status do proprietário");
                            return RetProp;
                        }
                    }

                    break;

                case StatusDeVeiculo.PROP_ATUALIZADO:

                    break;
                case StatusDeVeiculo.PROP_ATUALIZADO_NULL:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Status), Status, null);
            }

            var CurStatus = Veiculo.Status;

            return AlterarStatusDoObjeto(Veiculo, Status, OperadorID, Observacoes, () =>
            {
                Veiculo.Status = Status;
                Log.ToInformation($"O status do veículo #{Veiculo.RegistroID:VeiculoID} foi alterado de {CurStatus:StatusAtual} para {Veiculo.Status:NovoStatus}.");

            });

        }

        public RetOk AlterarStatusDosVeiculos(Veiculo[] Veiculos, StatusDeVeiculo Status, int OperadorID)
        {
            foreach (var Veiculo in Veiculos)
            {
                var Ret = AlterarStatusDoVeiculo(Veiculo, Status, OperadorID);
                if (!Ret)
                {
                    Log.AddVar("Status", Status).ToError(Ret.Exception, $"Não foi possível alterar o status do veículo: #{Veiculo.RegistroID:VeiculoID}");
                    return Ret;
                }
            }

            return new RetOk();
        }

        public RetOk AlterarStatusDaConvocacao(ConvocacaoAgregada Convocacao, StatusDeConvocacao Status, int OperadorID, string Observacoes = null)
        {

            if (Convocacao.Status == Status)
            {
                Log.AddVar("ConvocacaoID", Convocacao.RegistroID)
                    .AddVar("Status", Status)
                    .Verbose("O status da convocação não teve alteração.");
            }

            switch (Status)
            {
                case StatusDeConvocacao.CONVOCACAO_NAO_LOCALIZADA:
                    break;
                case StatusDeConvocacao.NAO_INICIADO:
                    break;
                case StatusDeConvocacao.BUSCANDO_CONTATO:

                    var RetVeiculo = AlterarStatusDoVeiculo(Convocacao.Veiculo, StatusDeVeiculo.EM_CONVOCACAO, OperadorID);
                    if (!RetVeiculo)
                    {
                        Log.AddVar("Convocacao", Convocacao).ToError($"Ocorreu um erro alterando o status do veículo da convocação.");
                        return RetVeiculo;
                    }

                    var RetProp = AlterarStatusDeProprietario(Convocacao.Veiculo.Proprietarios.First(), StatusDeProprietario.PROCURANDO, OperadorID);
                    if (!RetProp)
                    {
                        Log.AddVar("Convocacao", Convocacao).ToError($"Ocorreu um erro alterando o status do proprietario do veículo da convocação.");
                        return RetVeiculo;
                    }

                    break;
                case StatusDeConvocacao.AGENDADA:
                    var RetVeiculo6 = AlterarStatusDoVeiculo(Convocacao.Veiculo, StatusDeVeiculo.AGENDADO, OperadorID, Observacoes);
                    if (!RetVeiculo6)
                    {
                        return RetVeiculo6;
                    }
                    break;
                case StatusDeConvocacao.NAO_CONCLUSIVEL:
                    var RetVeiculo4 = AlterarStatusDoVeiculo(Convocacao.Veiculo, StatusDeVeiculo.NAO_LOCALIZADO, OperadorID, Observacoes);
                    if (!RetVeiculo4)
                    {
                        return RetVeiculo4;
                    }
                    break;
                case StatusDeConvocacao.JA_EFETUADA_INTERNO:
                    var RetVeiculo1 = AlterarStatusDoVeiculo(Convocacao.Veiculo, StatusDeVeiculo.RECALL_EFETUADO_INTERNO, OperadorID, Observacoes);
                    if (!RetVeiculo1)
                    {
                        return RetVeiculo1;
                    }
                    break;
                case StatusDeConvocacao.JA_EFETUADA_EXTERNO:
                    var RetVeiculo2 = AlterarStatusDoVeiculo(Convocacao.Veiculo, StatusDeVeiculo.RECALL_EFETUADO_EXTERNO, OperadorID, Observacoes);
                    if (!RetVeiculo2)
                    {
                        return RetVeiculo2;
                    }
                    break;
                case StatusDeConvocacao.SEM_INTERESSE:
                    var RetVeiculo3 = AlterarStatusDoVeiculo(Convocacao.Veiculo, StatusDeVeiculo.RECALL_IGNORADO, OperadorID, Observacoes);
                    if (!RetVeiculo3)
                    {
                        return RetVeiculo3;
                    }
                    break;
                case StatusDeConvocacao.VEICULO_FORA_CIRCULACAO:
                    var RetVeiculo5 = AlterarStatusDoVeiculo(Convocacao.Veiculo, StatusDeVeiculo.FORA_CIRCULACAO, OperadorID, Observacoes);
                    if (!RetVeiculo5)
                    {
                        return RetVeiculo5;
                    }
                    break;

                case StatusDeConvocacao.RECALL_EFETUADO:
                    var RetVeiculo7 = AlterarStatusDoVeiculo(Convocacao.Veiculo, StatusDeVeiculo.RECALL_EFETUADO_INTERNO, OperadorID, Observacoes);
                    if (!RetVeiculo7)
                    {
                        return RetVeiculo7;
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Status), Status, null);
            }

            return AlterarStatusDoObjeto(Convocacao, Status, OperadorID, Observacoes, () =>
            {
                Convocacao.Status = Status;
            });

        }

        private RegistroDeTelefone[] ObterTelefonesNaoContatados(Proprietario Proprietario, int OperadorID, string Observacoes)
        {

            return Proprietario.Contatos.Telefones.Where(x =>
             {
                 switch (x.Status)
                 {
                     case StatusDeTelefoneDeProprietario.LISTADO:
                     case StatusDeTelefoneDeProprietario.INDICADO:
                     case StatusDeTelefoneDeProprietario.RETORNAR:
                     case StatusDeTelefoneDeProprietario.ATUALIZADO:
                         return true;
                     case StatusDeTelefoneDeProprietario.SEM_CONTATO:
                     case StatusDeTelefoneDeProprietario.NAO_PROPRIETARIO:
                     case StatusDeTelefoneDeProprietario.PROPRIETARIO_CONTATADO:
                     case StatusDeTelefoneDeProprietario.INVALIDO:
                     case StatusDeTelefoneDeProprietario.DESCARTADO:
                         return false;

                     default:
                         throw new ArgumentOutOfRangeException();
                 }
             }).ToArray();




        }

        public RetOk AlterarStatusDoTelefone(RegistroDeTelefone Telefone, StatusDeTelefoneDeProprietario Status, int OperadorID, string Observacoes = null)
        {
            if (Telefone.Status == Status)
            {
                Log.AddVar("TelefoneID", Telefone.RegistroID)
                    .AddVar("Status", Status)
                    .Verbose("O status do telefone não teve alteração.");
            }

            return AlterarStatusDoObjeto(Telefone, Status, OperadorID, Observacoes, () =>
            {
                Telefone.Status = Status;
            });
        }

        public RetOk AlterarStatusDoAgendamento(Agendamento Agendamento, StatusDeAgendamento Status, int OperadorID, string Observacoes = null)
        {

            switch (Status)
            {
                case StatusDeAgendamento.INDEFINIDO:
                    break;
                case StatusDeAgendamento.AGENDADO:
                    var Ret = AlterarStatusDaConvocacao(_Service.ObterConvocacao(Agendamento.RefIDs.ConvocacaoID), StatusDeConvocacao.AGENDADA, OperadorID);
                    if (!Ret)
                    {
                        return Ret;
                    }
                    break;
                case StatusDeAgendamento.CONCLUIDO:
                    var Ret1 = AlterarStatusDaConvocacao(_Service.ObterConvocacao(Agendamento.RefIDs.ConvocacaoID), StatusDeConvocacao.RECALL_EFETUADO, OperadorID);
                    if (!Ret1)
                    {
                        return Ret1;
                    }
                    break;
                case StatusDeAgendamento.CANCELADO:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Status), Status, null);
            }
            return AlterarStatusDoObjeto(Agendamento, Status, OperadorID, Observacoes, () =>
            {
                Agendamento.Status = Status;
            });
        }
    }
}
