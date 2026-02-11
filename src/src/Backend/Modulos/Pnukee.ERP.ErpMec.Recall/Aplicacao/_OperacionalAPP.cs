using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Web;

namespace Pnukee.ERP.ErpMec.Recall.Aplicacao
{
    internal partial class RecallAPP
    {

        public RecallParaConvocacao[] ObterRecallsParaOperacao(int ClienteID)
        {

            return Service.ObterRecallsParaOperacao(ClienteID);

        }
        public AnaliseDeConvocacao ObterAnaliseDeConvocacao(RecallIdent Recall)
        {
            using var CN = IniciarConexaoDeLote();

            var AnaliseDeConvocacao = new AnaliseDeConvocacao();

            AnaliseDeConvocacao.Recall = Service.ObterRecall(Recall.RegistroID);
            AnaliseDeConvocacao.Veiculos = Service.ObterVeiculosDeOperacao(Recall);
            AnaliseDeConvocacao.Convocacoes = Service.ObterConvocacoesDosVeiculos(AnaliseDeConvocacao.Veiculos.Select(x => x.RegistroID).ToArray());
            AnaliseDeConvocacao.Agendamentos = Service.ObterAgendamentosDoRecall(Recall.RegistroID);

            return AnaliseDeConvocacao;
        }

        public Veiculo ObterVeiculo(int VeiculoID)
        {
            return Service.ObterVeiculoPeloID(VeiculoID);
        }

        public ConvocacaoAgregada ObterConvocacaoDoVeiculo(Veiculo Veiculo)
        {

            return Service.ObterConvocacaoDoVeiculo(Veiculo);

        }

        public RetornoDeOperacao<ConvocacaoAgregada> CriarConvocacao(Veiculo Veiculo, int OperadorID)
        {

            var Convocacao = Service.ObterConvocacaoDoVeiculo(Veiculo);
            if (Convocacao is not null)
            {
                var Ex = new UIERPWStatusException(406, "O veículo já tem uma convocação iniciada.", true);
                Log.ToError(Ex, $"O veículo #{Veiculo.RegistroID:VeiculoID} já tem a convocação #{Convocacao.RegistroID:ConvocacaoID} aberta.");
                return new RetornoDeOperacao<ConvocacaoAgregada>(Ex);
            }


            var NovaConvocacao = new Convocacao()
            {
                DataInicio = DateTime.Now,
                RefIDs =
                {
                    OperadorID = OperadorID,
                    RecallID = Veiculo.RefIDs.RecallID,
                    VeiculoID = Veiculo.RegistroID
                }
            };


            using var Trans = IniciarTransacao(Service);

            var RetSalva = Service.SalvarConvocacao(NovaConvocacao);
            if (!RetSalva)
            {
                Trans.Cancelar();
                return RetSalva.ToRetornoDeOperacaoException<ConvocacaoAgregada>();
            }

            Convocacao = Service.ObterConvocacaoDoVeiculo(Veiculo);

            var StatusMgr = new StatusManager(this.Service, Sistema.ObterLogManager());
            var RetStatus = StatusMgr.AlterarStatusDaConvocacao(Convocacao, StatusDeConvocacao.BUSCANDO_CONTATO, OperadorID);
            if (!RetStatus)
            {
                Trans.Cancelar();
                return RetStatus.ToRetornoDeOperacaoException<ConvocacaoAgregada>();
            }

            Trans.Confirmar();
            return new RetornoDeOperacao<ConvocacaoAgregada>(Convocacao);

        }

        public RetOk ProcessarResultadoDoContato(ConvocacaoAgregada Convocacao, int ContatoID, int OperadorID, ParametrosDeContatoEfetuado Params)
        {

            if (Params.Adicionais is IValidavel Validavel)
            {
                var Validacao = Validavel.Validate();
                if (!Validacao)
                {
                    Log.AddVar("Params", Params)
                        .Error(Validacao.Exception, "Os parâmetros adicionais são inválidos para a requisição");
                    return new RetOk(new ERPWStatusException(400, ErrorCodes.BAD_REQUEST, Validacao.Exception.Message));
                }
            }


            return Service.ProcessarResultadoDoContato(Convocacao, ContatoID, OperadorID, Params);


        }

        public ConvocacaoAgregada ObterConvocacao(int ConvocacaoID)
        {
            return Service.ObterConvocacao(ConvocacaoID);

        }

        public Agendamento ObterAgendamento(int AgendamentoID)
        {
            return Service.ObterAgendamento(AgendamentoID);
        }

        public RetOk ConfirmarAgendamento(ConvocacaoAgregada Convocacao, Agendamento Agendamento, AgendamentoInfoDados AgendamentoConfirmParams, int OperadorID)
        {
            var Info = new AgendamentoInfo()
            {
                OS = AgendamentoConfirmParams.OS,
                Valor = AgendamentoConfirmParams.Valor,
                RefIDs =
                {
                    AgendamentoID = Agendamento.RegistroID
                }
            };

            using var Trans = IniciarTransacao(Service);

            var Ret = Service.SalvarAgendamentoInfo(Info);
            if (!Ret)
            {
                Trans.Cancelar();
                Log.AddVar("ConvocacaoID", Convocacao.RegistroID)
                    .AddVar("AgendamentoID", Agendamento.RegistroID)
                    .AddVar("AgendamentoInfo", AgendamentoConfirmParams).ToError(Ret.Exception, $"Não foi possível salvar as informações de agendamento.");

                return Ret;
            }


            var StatusManager = new StatusManager(Service, Sistema.ObterLogManager());

            var RetStatus = StatusManager.AlterarStatusDoAgendamento(Agendamento, StatusDeAgendamento.CONCLUIDO, OperadorID);
            if (!RetStatus)
            {
                Trans.Cancelar();
                Log.AddVar("ConvocacaoID", Convocacao.RegistroID)
                    .AddVar("AgendamentoID", Agendamento.RegistroID)
                    .AddVar("AgendamentoInfo", AgendamentoConfirmParams).ToError(RetStatus.Exception, $"Não foi possível alterar os status do agendamento.");

                return RetStatus;
            }


            Trans.Confirmar();
            return new RetOk();
        }
        public RetOk InvalidarAgendamento(ConvocacaoAgregada Convocacao, int AgendamentoID, int OperadorID, ParametrosDeCancelamentoDeAgendamento Params)
        {

            if (Params.Adicionais is IValidavel Validavel)
            {
                var Validacao = Validavel.Validate();
                if (!Validacao)
                {
                    Log.AddVar("Params", Params)
                        .Error(Validacao.Exception, "Os parâmetros adicionais são inválidos para a requisição");
                    return new RetOk(new ERPWStatusException(400, ErrorCodes.BAD_REQUEST, Validacao.Exception.Message));
                }
            }



            switch (Params.TipoDeInvalidacao)
            {
                case TiposInvalidacaoDeAgendamento.REAGENDAMENTO:
                    return Service.Reagendar(Convocacao, AgendamentoID, OperadorID, Params);
                case TiposInvalidacaoDeAgendamento.CANCELAMENTO:
                    return Service.CancelarAgendamento(Convocacao, AgendamentoID, OperadorID, Params);
                case TiposInvalidacaoDeAgendamento.INDEFINIDO:
                default:
                    throw new ArgumentOutOfRangeException();
            }

        }

        public RetornoDeOperacao<ObservacaoDeConvocacao> AdicionarObservacao(ConvocacaoAgregada Convocacao, int OperadorID, string Observacao)
        {
            var Obs = new ObservacaoDeConvocacao()
            {
                Data = DateTime.Now,
                Observacao = Observacao,
                RefIDs =
                {
                    OperadorID = OperadorID,
                    ConvocacaoID = Convocacao.RegistroID
                },

            };

            var Ret = Service.AdicionarObservacao(Obs);
            if (!Ret) return Ret.ToRetornoDeOperacaoException<ObservacaoDeConvocacao>();

            return new RetornoDeOperacao<ObservacaoDeConvocacao>(Obs);

        }

        public async Task<RetornoDeOperacao<byte[]>> CriarRelatorioDoVeiculo(Veiculo Veiculo, StringValues TokenHeaderValue)
        {

            var Token = TokenHeaderValue.First();

            if (Token.StartsWith("token ", StringComparison.OrdinalIgnoreCase))
            {
                Token = Token.Remove(0, "Token ".Length);
            }

            Token = Uri.EscapeDataString(Token);

            var Configs = Sistema.APIsConfigs.FirstOrDefault(x => x.APINome.Equals("PDF2API", StringComparison.OrdinalIgnoreCase)).APIConfigs;

            var EndPoint = Configs.GetValue<string>("EndPoint");
            var APIToken = Configs.GetValue<string>("Authorization");
            var ReportEndPointTemplate = Configs.GetValue<string>("ReportEndPointTemplate");
            var Margens = Configs.GetValue<double>("MargemInchs");
            var EndPointGerar = new Uri(EndPoint);

            var JRequest = new
            {
                url = string.Format(ReportEndPointTemplate, Veiculo.RegistroID, Token),
                inline = false,
                options = new
                {
                    marginTop = Margens,
                    marginBottom = Margens,
                    marginLeft = Margens,
                    marginRight = Margens
                }
            };

            var Params = JsonConvert.SerializeObject(JRequest);
            var RI = new JsonRequestInfo(EndPointGerar, HttpPostMetodos.POST, Params);
            RI.Headers.Add("Authorization", APIToken);

            Log.AddVar("Report EndPoint", JRequest.url)
                .Information("Requisitando Conversão do relatório em PDF de API2PDF.com");

            var Ret = EndPointGerar.Post(RI);
            if (!Ret.Sucesso)
            {
                Log.AddVar("Request", JRequest)
                    .AddVar("VeiculoID", Veiculo.RegistroID).Error(Ret.Exception, "Ocorreu um erro gerando o pdf através da api api2pdf");
                return Ret.To<byte[]>();
            }


            Uri EndPointGet = null;
            try
            {
                var J = JObject.Parse(Ret.Retorno);
                EndPointGet = new Uri(J.Value<string>("FileUrl"));

                Log.AddVar("PDF EndPoint", EndPointGet.ToString())
                    .Information("Requisitando o arquivo PDF de API2PDF.com");

                using HttpClient client = new HttpClient();
                await using Stream streamToReadFrom = await client.GetStreamAsync(EndPointGet);

                using var MS = new MemoryStream();
                // streamToReadFrom.Position = 0;
                await streamToReadFrom.CopyToAsync(MS);

                return new RetornoDeOperacao<byte[]>(MS.ToArray());

            } catch (Exception e)
            {
                Log.AddVar("Request", JRequest)
                    .AddVar("VeiculoID", Veiculo.RegistroID)
                    .AddVar("Url PDF", EndPointGet?.ToString()).Error(e, "Ocorreu um erro obtendo o pdf gerado através da api api2pdf");

                return Ret.To<byte[]>();
            }

        }


    }
}
