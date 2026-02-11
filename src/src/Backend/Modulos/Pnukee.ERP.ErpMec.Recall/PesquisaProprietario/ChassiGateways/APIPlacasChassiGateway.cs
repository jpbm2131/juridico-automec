using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.Interfaces.BackEnd.Gerais;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Docs;

namespace Pnukee.ERP.ErpMec.Recall.PesquisaProprietario
{
    internal class APIPlacasChassiGateway : ChassiInfoGateway
    {
        private APIPlacasChassiGatewayConfigs _APIConfigs;

        public APIPlacasChassiGateway(LoggerManager LogManager, APIConfigsContainer[] Configs) : base(LogManager, Configs)
        {
        }

        public APIPlacasChassiGatewayConfigs APIConfigs => _APIConfigs ??= base.CriarConfigs<APIPlacasChassiGatewayConfigs>();
        #region Overrides of APIGatewayBase

        protected override bool ChecarAtivo()
        {
            return this.APIConfigs.Ativo;
        }

        public override string Nome => "API PLacas";

        #endregion

        #region Overrides of ChassiInfoGateway

        protected override RetornoDeOperacao<DonoDeVeiculoScanInfo> PesquisarProprietarioPeloChassiOuPlaca(IIDentificadorDeVeiculo IDentVeiculo)
        {

            var Result = this.BuscarDonoDoVeiculo(IDentVeiculo, true);
            if (!Result)
            {
                Result = this.BuscarDonoDoVeiculo(IDentVeiculo, false);
            }

            if (!Result)
            {
                return Result.To<DonoDeVeiculoScanInfo>();
            }

            var RetSaldo = this.ObterSaldoDoServico(IDentVeiculo);

            try
            {
                var RetInfo = new DonoDeVeiculoScanInfo()
                {
                    APIResult = new APIResultInfo(IDentVeiculo.Chassi, PesquisaAPIKeyTipos.VEICULO)
                    {
                        Consulta = Result.Retorno.retorno,
                        Saldo = RetSaldo.Retorno.retorno

                    },
                    Dono = new DonoDoVeiculo()
                    {
                        Nome = Result.Retorno.retorno.nomeProprietario.PCase(),
                        UDoc = UDoc.TryParse(Result.Retorno.retorno.docProprietario)
                    },
                    SaldoConsmido = true,
                    SaldoRestante = RetSaldo.Retorno.retorno.Saldo * this.APIConfigs.CustoConsulta,
                    CustoPesquisa = this.APIConfigs.CustoConsulta
                };

                return new RetornoDeOperacao<DonoDeVeiculoScanInfo>(RetInfo);

            } catch (Exception e)
            {
                Log.AddVar("Gateway Configs", this.APIConfigs)
                    .AddVar("Dados da API", new
                    {
                        Consulta = Result.Retorno.retorno,
                        Saldo = RetSaldo.Retorno.retorno

                    })
                    .AddVar("Veiculo Info", IDentVeiculo)
                    .ToError(e, $"Ocorreu um erro converte do os dados do gateway para objeto padrão no Gateway {this.Nome:Gateway}.");
                return new RetornoDeOperacao<DonoDeVeiculoScanInfo>(new ERPException("Ocorreu um erro converte do os dados do gateway para objeto padrão no Gateway.", e));
            }
        }

        private RetornoDeOperacao<APIPlacaResult<RetornoSaldo>> ObterSaldoDoServico(IIDentificadorDeVeiculo IDentVeiculo)
        {
            var SaldoEndpoint = APIConfigs.SaldoEntPointTemplate;
            SaldoEndpoint = SaldoEndpoint.Replace("{Token}", APIConfigs.Token, StringComparison.OrdinalIgnoreCase);
            var UrlSaldo = new Uri(SaldoEndpoint);

            var RetSaldo = UrlSaldo.Get();

            if (!RetSaldo)
            {
                Log.AddVar("Gateway Configs", this.APIConfigs)
                    .AddVar("Retorno da API", RetSaldo.Retorno)
                    .AddVar("Veiculo Info", IDentVeiculo)
                    .ToFatal($"Não foi possível obtrer o saldo da api Gateway {this.Nome:Gateway}.");

                return new RetornoDeOperacao<APIPlacaResult<RetornoSaldo>>(new ERPException($"Não foi possível obtrer o saldo da API de consulta de chassi"));
            }

            try
            {
                var SaldoInfo = JsonConvert.DeserializeObject<APIPlacaResult<RetornoSaldo>>(RetSaldo.Retorno);
                if (!SaldoInfo.success)
                {
                    Log.AddVar("Gateway Configs", this.APIConfigs)
                        .AddVar("Retorno da API", RetSaldo.Retorno)
                        .AddVar("Veiculo Info", IDentVeiculo)
                        .ToError($"O retorno da api para saldo retornou uma flag de sucesso false no Gateway {this.Nome:Gateway}.");
                    return new RetornoDeOperacao<APIPlacaResult<RetornoSaldo>>(new ERPException($"Ocorreu um erro efetuando o parse do retorno da consulta de saldo do gateway de consulta de chassi"));
                }

                Log.AddVar("Retorno de API", RetSaldo.Retorno).ToInformation($"Saldo remanescente no {this.Nome:Gateway} de {SaldoInfo.retorno.Saldo:Saldo} consultas (Créditos).");
                return new RetornoDeOperacao<APIPlacaResult<RetornoSaldo>>(SaldoInfo);

            } catch (Exception e)
            {
                Log.AddVar("Gateway Configs", this.APIConfigs)
                    .AddVar("Retorno da API", RetSaldo.Retorno)
                    .AddVar("Veiculo Info", IDentVeiculo)
                    .ToError(e, $"Ocorreu um erro consultando o saldo do Gateway {this.Nome:Gateway}.");
                return new RetornoDeOperacao<APIPlacaResult<RetornoSaldo>>(new ERPException("Ocorreu um erro efetuando o parse do retorno de Saldo da consulta de chassi"));
            }



        }

        private RetornoDeOperacao<APIPlacaResult<RetornoChassi>> BuscarDonoDoVeiculo(IIDentificadorDeVeiculo IDentVeiculo, bool BuscarPelaPlaca, int BuscasQuant = 0)
        {
            var Endpoint = BuscarPelaPlaca ? APIConfigs.PlacaEndPointTemplate : APIConfigs.ChassiEndPointTemplate;
            Endpoint = Endpoint.Replace("{Token}", APIConfigs.Token, StringComparison.OrdinalIgnoreCase);

            FormattableString LogInfo = $"Consulta da placa {IDentVeiculo.Placa:Placa} do chassi {IDentVeiculo.Chassi:Chassi} realizada no Gateway {this.Nome:Gateway}";

            if (BuscarPelaPlaca)
            {
                Endpoint = Endpoint.Replace("{Placa}", IDentVeiculo.Placa, StringComparison.OrdinalIgnoreCase);
            } else
            {
                LogInfo = $"Consulta do chassi {IDentVeiculo.Placa:Chassi} realizada no Gateway {this.Nome:Gateway}";
                Endpoint = Endpoint.Replace("{Chassi}", IDentVeiculo.Chassi, StringComparison.OrdinalIgnoreCase);
            }


            var Url = new Uri(Endpoint);
            var Ret = Url.Get();
            if (!Ret)
            {
                Log.AddVar("Gateway Configs", this.APIConfigs)
                    .ToError(Ret.Exception, $"Ocorreu um erro consultando a o Gateway {this.Nome:Gateway}.");
                return Ret.To<APIPlacaResult<RetornoChassi>>();
            }


            var Result = ParseAPIResult(Ret.Retorno, IDentVeiculo);
            if (!Result && Result.Exception is APIEnfileiradaException && BuscasQuant <= 5)
            {
                Log.Debug($"Efetuando nova busca ({BuscasQuant + 1}) em 10 segundos");
                Thread.Sleep(10000);
                return BuscarDonoDoVeiculo(IDentVeiculo, BuscarPelaPlaca, BuscasQuant + 1);
            } else if (!Result)
            {
                Log.AddVar("Retorno de API", Ret.Retorno)
                    .AddVar("UDoc Proprietário", Result.Retorno.retorno.docProprietario)
                    .AddVar("Nome Proprietário", Result.Retorno.retorno.nomeProprietario)
                    .Error(Result.Exception, "Não foi possível obter informações do chassi na api placas");
            }


            if (Result)
            {
                Log.AddVar("Retorno de API", Ret.Retorno)
                    .AddVar("UDoc Proprietário", Result.Retorno.retorno.docProprietario)
                    .AddVar("Nome Proprietário", Result.Retorno.retorno.nomeProprietario)
                    .ToInformation(LogInfo);
            }

            return Result;
        }

        private RetornoDeOperacao<APIPlacaResult<RetornoChassi>> ParseAPIResult(string DadosDaAPI, IIDentificadorDeVeiculo IDentVeiculo)
        {

            try
            {

                var JRet = JToken.Parse(DadosDaAPI);
                var Sucesso = JRet.Value<bool>("success");
                if (!Sucesso)
                {
                    var Ret = JRet["retorno"];
                    if (Ret.Type == JTokenType.String)
                    {
                        if (Ret.ToString().Equals("Placa na fila... aguarde!", StringComparison.OrdinalIgnoreCase))
                        {
                            Log.AddVar("Gateway Configs", this.APIConfigs)
                                .AddVar("Retorno da API", DadosDaAPI)
                                .AddVar("Veiculo Info", IDentVeiculo)
                                .ToWarning($"O Gateway {this.Nome:Gateway} mensagem de enfileiramento da placa: {Ret.ToString():MensagemErro}.");

                            return new RetornoDeOperacao<APIPlacaResult<RetornoChassi>>(new APIEnfileiradaException());

                        }


                        Log.AddVar("Gateway Configs", this.APIConfigs)
                            .AddVar("Retorno da API", DadosDaAPI)
                            .AddVar("Veiculo Info", IDentVeiculo)
                            .ToWarning($"O Gateway {this.Nome:Gateway} retornou uma mensagem fora de padrão: {Ret.ToString():MensagemErro}.");
                        return new RetornoDeOperacao<APIPlacaResult<RetornoChassi>>(new ERPException(Ret.ToString()));
                    }
                }

                var ChassiInfo = JsonConvert.DeserializeObject<APIPlacaResult<RetornoChassi>>(DadosDaAPI);
                if (!ChassiInfo.success)
                {
                    Log.AddVar("Gateway Configs", this.APIConfigs)
                        .AddVar("Retorno da API", DadosDaAPI)
                        .AddVar("Veiculo Info", IDentVeiculo)
                        .ToError($"O retorno da api retornou uma flag de sucesso false no Gateway {this.Nome:Gateway}.");
                    return new RetornoDeOperacao<APIPlacaResult<RetornoChassi>>(new ERPException("Ocorreu um erro efetuando o parse do retorno da consulta de chassi"));
                }

                return new RetornoDeOperacao<APIPlacaResult<RetornoChassi>>(ChassiInfo);

            } catch (Exception e)
            {
                Log.AddVar("Gateway Configs", this.APIConfigs)
                    .AddVar("Retorno da API", DadosDaAPI)
                    .AddVar("Veiculo Info", IDentVeiculo)
                    .ToError(e, $"Ocorreu um erro efetuando o parse do retorno da consulta de chassi no Gateway {this.Nome:Gateway}.");
                return new RetornoDeOperacao<APIPlacaResult<RetornoChassi>>(new ERPException("Ocorreu um erro efetuando o parse do retorno da consulta de chassi", e));
            }
        }

        #endregion


        public class APIPlacaResult<T>
        {
            public bool success { get; set; }
            public T retorno { get; set; }
            public string data { get; set; }
        }

        public class RetornoSaldo
        {
            public decimal Saldo { get; set; }
        }

        public class RetornoChassi
        {
            public string placa { get; set; }
            public string nomeProprietario { get; set; }
            public string tipoDocProprietario { get; set; }
            public string docProprietario { get; set; }
            public string chassi { get; set; }
            public string renavam { get; set; }
        }



    }

    public class APIEnfileiradaException : Exception
    {
    }

    internal class APIPlacasChassiGatewayConfigs
    {
        #region Implementation of IGatewayConfig

        public bool Ativo { get; set; }
        public string Token { get; set; }
        public string ChassiEndPointTemplate { get; set; }
        public string PlacaEndPointTemplate { get; set; }
        public decimal CustoConsulta { get; set; }
        public string SaldoEntPointTemplate { get; set; }

        #endregion
    }
}
