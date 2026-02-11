using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Gerais;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Contatos;
using Pnukee.Framework.Net.Cadastal.Docs;
using Pnukee.Framework.Net.Web;

namespace Pnukee.ERP.ErpMec.Recall.PesquisaProprietario
{
    internal class SoaWebServicesContGateway : ContatosInfoGateway
    {
        private SoaWebServicesGatewayConfigs _APIConfigs;
        public SoaWebServicesGatewayConfigs APIConfigs => _APIConfigs ??= base.CriarConfigs<SoaWebServicesGatewayConfigs>();

        public SoaWebServicesContGateway(LoggerManager LogManager, APIConfigsContainer[] Configs) : base(LogManager, Configs)
        {
        }

        #region Overrides of APIGatewayBase

        protected override bool ChecarAtivo()
        {
            return APIConfigs.Ativo;
        }

        public override string Nome => "SoaWebServices";

        #endregion

        #region Overrides of ContatoInfoGateway

        protected override RetornoDeOperacao<ProprietarioScanInfo> PesquisarProprietarioPeloUDoc(UDoc UDoc)
        {

            if (UDoc.Tipo != UDocTipos.CPF)
            {
                Log.AddVar("UDoc", UDoc.ToString()).Debug($"O Gateway {this.Nome:Gateway} não processa CNPJ.");
                return new RetornoDeOperacao<ProprietarioScanInfo>(new ProprietarioScanInfo());
            }

            var Endpoint = APIConfigs.EndPointTemplate;
            var Url = new Uri(Endpoint);

            var JsonCredenciais = ObterJsonRequest(UDoc);

            var Ret = Url.PostJson(JsonCredenciais);
            if (!Ret)
            {
                Log.AddVar("Gateway Configs", this.APIConfigs).ToError(Ret.Exception, $"Ocorreu um erro consultando a o Gateway {this.Nome:Gateway}.");
                return Ret.To<ProprietarioScanInfo>();
            }

            var RetValidacao = this.ValidarResponse(Ret.Retorno);
            if (!RetValidacao)
            {
                return Ret.To<ProprietarioScanInfo>();
            }

            Log.AddVar("Retorno de API", Ret.Retorno).ToInformation($"Consulta {this.Nome:Gateway} realizada para o UDoc {UDoc:UDoc}");

            SOAResult SoaResult;
            SoaSaldoResult SaldoInfo;

            try
            {
                SoaResult = JsonConvert.DeserializeObject<SOAResult>(Ret.Retorno);

            } catch (Exception e)
            {
                Log.AddVar("Gateway Configs", this.APIConfigs)
                    .AddVar("Retorno da API", Ret.Retorno)
                    .AddVar("UDoc", UDoc.ToString())
                    .ToError(e, $"Ocorreu um erro efetuando o parse do retorno da consulta de contatos no Gateway {this.Nome:Gateway}.");
                return new RetornoDeOperacao<ProprietarioScanInfo>(new ERPException("Ocorreu um erro efetuando o parse do retorno da consulta de contatos", e));
            }


            var SaldoEndpoint = APIConfigs.SaldoEndPointTemplate;
            var UrlSaldo = new Uri(SaldoEndpoint);

            var XMLCredenciais = ObterXMLCredenciais();

            var RI = new RawDataRequestInfo(UrlSaldo, HttpPostMetodos.POST, XMLCredenciais);
            RI.Headers.Add("Content-Type", "text/xml");
            var RetSaldo = UrlSaldo.PostRaw(RI);

            if (!RetSaldo)
            {
                Log.AddVar("Gateway Configs", this.APIConfigs)
                    .AddVar("Retorno da API", RetSaldo.Retorno)
                    .AddVar("UDoc", UDoc)
                    .ToFatal($"Não foi possível obtrer o saldo da API Gateway {this.Nome:Gateway} de contatos.");
                return new RetornoDeOperacao<ProprietarioScanInfo>(new ERPException($"Não foi possível obtrer o saldo da API de consulta de contatos"));
            }

            try
            {
                var SaldoInfoRet = ParseSaldoResult(RetSaldo.Retorno);
                if (!SaldoInfoRet)
                {
                    Log.AddVar("Gateway Configs", this.APIConfigs)
                        .AddVar("Retorno da API", RetSaldo.Retorno)
                        .AddVar("UDoc", UDoc.ToString())
                        .ToError($"Ocorreu um erro efetuando o parse do XML de saldo da API do Gateway {this.Nome:Gateway}.");
                    return new RetornoDeOperacao<ProprietarioScanInfo>(new ERPException($"Ocorreu um erro efetuando o parse do XML de saldo da API do Gateway "));
                }


                SaldoInfo = SaldoInfoRet.Retorno;
                if (!SaldoInfo.Sucesso)
                {
                    Log.AddVar("Gateway Configs", this.APIConfigs)
                        .AddVar("Retorno da API", RetSaldo.Retorno)
                        .AddVar("UDoc", UDoc.ToString())
                        .ToError($"O retorno da api para saldo retornou uma flag de sucesso false no Gateway {this.Nome:Gateway}.");
                    return new RetornoDeOperacao<ProprietarioScanInfo>(new ERPException($"Ocorreu um erro efetuando o parse do retorno da consulta de saldo do gateway"));
                }


                Log.AddVar("Retorno de API", RetSaldo.Retorno).ToInformation($"Saldo remanescente no {this.Nome:Gateway} de R$ {SaldoInfo.Saldo:Saldo}.");

            } catch (Exception e)
            {
                Log.AddVar("Gateway Configs", this.APIConfigs)
                    .AddVar("Retorno da API", RetSaldo.Retorno)
                    .AddVar("UDoc", UDoc.ToString())
                    .ToError(e, $"Ocorreu um erro consultando a o Gateway {this.Nome:Gateway}.");
                return new RetornoDeOperacao<ProprietarioScanInfo>(new ERPException("Ocorreu um erro efetuando o parse do retorno de Saldo da consulta de chassi"));
            }

            try
            {

                var Prop = ExtrairProprietario(SoaResult);
                var RetInfo = new ProprietarioScanInfo()
                {
                    APIResult = new APIResultInfo(Prop.UDoc.ToString(false), PesquisaAPIKeyTipos.UDOC)
                    {
                        Consulta = SoaResult,
                        Saldo = SaldoInfo

                    },
                    Proprietario = Prop,
                    SaldoConsmido = true,
                    SaldoRestante = SaldoInfo.Saldo,
                    CustoPesquisa = this.APIConfigs.CustoConsulta
                };

                return new RetornoDeOperacao<ProprietarioScanInfo>(RetInfo);

            } catch (Exception e)
            {
                Log.AddVar("Gateway Configs", this.APIConfigs)
                    .AddVar("Dados da API", new
                    {
                        Consulta = SoaResult,
                        Saldo = SaldoInfo

                    })
                    .AddVar("UDoc", UDoc)
                    .ToError(e, $"Ocorreu um erro ao converter do os dados do gateway para objeto padrão no Gateway de consulta de contatos {this.Nome:Gateway}.");
                return new RetornoDeOperacao<ProprietarioScanInfo>(new ERPException("Ocorreu um erro ao converter os dados do gateway para objeto padrão no Gateway de contato.", e));
            }



        }

        private RetOk ValidarResponse(string RetornoDeAPI)
        {

            try
            {

                var J = JToken.Parse(RetornoDeAPI);
                if (J.Type != JTokenType.Object)
                {
                    var Ex = new ERPException("O retorno de API não é um objeto json");
                    Log.AddVar("Retorno de API", RetornoDeAPI)
                        .ToError(Ex);

                    return new RetOk(Ex);
                }

                var JStatus = J["Status"];
                if (JStatus is null || JStatus.Type != JTokenType.Boolean)
                {
                    var Ex = new ERPException("O retorno de API não tem a propriedade status, ou a propriedade não é um bool");
                    Log.AddVar("Retorno de API", RetornoDeAPI)
                        .ToError(Ex);

                    return new RetOk(Ex);
                }

                if (!J.Value<bool>("Status"))
                {
                    var Mensagem = J.Value<string>("Mensagem");
                    var Ex = new ERPException($"A API retornou um status false com a mensagem: {Mensagem}");
                    Log.AddVar("Retorno de API", RetornoDeAPI).
                        AddVar("Mensagem", Mensagem)
                        .ToError(Ex);

                    return new RetOk(Ex);
                }

                return new RetOk();

            } catch (Exception e)
            {

                Log.AddVar("Retorno de API", RetornoDeAPI)
                    .ToError(e, $"Ocorreu um erro efetuando a validação de retorno de API.");

                return new RetOk(e);
            }

        }

        private Proprietario ExtrairProprietario(SOAResult DTOApi)
        {
            var Ret = new Proprietario
            {
                Nome = DTOApi.Nome.PCase(),
                UDoc = UDoc.TryParse(DTOApi.Documento),
                DataCadastro = DateTime.Now,
                Contatos = this.ExtrairContados(DTOApi),
                Enderecos = this.ExtrairEnderecos(DTOApi)
            };

            return Ret;
        }

        private EnderecoDeProprietario[] ExtrairEnderecos(SOAResult DTOApi)
        {

            var Ret = new List<EnderecoDeProprietario>();

            if (DTOApi.Enderecos.SafeCount() > 0)
            {
                foreach (var EndItem in DTOApi.Enderecos)
                {
                    var Endereco = new EnderecoDeProprietario()
                    {
                        Bairro = EndItem.Bairro.PCase(),
                        CEP = EndItem.CEP,
                        Cidade = EndItem.Cidade.PCase(),
                        Complemento = EndItem.Complemento,
                        Endereco = EndItem.Logradouro.Ou(string.Empty) + ", " + EndItem.Numero.Ou(string.Empty),
                        UF = EndItem.Estado
                    };

                    Ret.Add(Endereco);

                }
            }

            return Ret.ToArray();

        }

        private Contatos ExtrairContados(SOAResult DTOApi)
        {

            var Emails = new List<RegistroDeEmail>();
            var Telefones = new List<RegistroDeTelefone>();

            if (DTOApi.Emails.SafeCount() > 0)
            {
                foreach (var EmailItem in DTOApi.Emails)
                {
                    if (Email.Validar(EmailItem.Email))
                    {
                        Emails.Add(new RegistroDeEmail()
                        {
                            Email = EmailItem.Email.ToLowerInvariant()
                        });

                    }
                }
            }


            if (DTOApi.Telefones.SafeCount() > 0)
            {
                foreach (var TelefoneItem in DTOApi.Telefones)
                {
                    if (Pnukee.Framework.Net.Cadastal.Contatos.Telefone.Validar(TelefoneItem.Numero))
                    {
                        Telefones.Add(new RegistroDeTelefone()
                        {
                            Telefone = TelefoneItem.Numero
                        });
                    }
                }
            }

            return new Contatos()
            {
                Emails = Emails.ToArray(),
                Telefones = Telefones.ToArray()
            };

        }

        private RetornoDeOperacao<SoaSaldoResult> ParseSaldoResult(string XMLSaldo)
        {
            try
            {
                var doc = XDocument.Parse(XMLSaldo);
                var Dados = JObject.Parse(JsonConvert.SerializeXNode(doc));

                var JDados = Dados.SelectToken("soap:Envelope.soap:Body.SaldoResponse.SaldoResult");

                return new RetornoDeOperacao<SoaSaldoResult>(new SoaSaldoResult()
                {
                    Saldo = JDados.Value<decimal>("Saldo"),
                    Sucesso = JDados.Value<bool>("Status"),
                });
            } catch (Exception e)
            {


                return new RetornoDeOperacao<SoaSaldoResult>(e);
            }



        }

        private string ObterXMLCredenciais()
        {

            return $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
  <soap:Body>
    <Saldo xmlns=""SOAWebServices"">
      <Credenciais>
        <Email>{APIConfigs.EmailAcesso}</Email>
        <Senha>{APIConfigs.Senha}</Senha>
      </Credenciais>
    </Saldo>
  </soap:Body>
</soap:Envelope>";

        }

        private string ObterJsonRequest(UDoc UDoc)
        {
            return @$"
                        {{
                          ""Credenciais"": {{
                            ""Email"": ""{APIConfigs.EmailAcesso}"",
                            ""Senha"": ""{APIConfigs.Senha}""
                          }},
                          ""Documento"": ""{UDoc.ToString(false)}""
                        }}
            ";


        }

        #endregion


        internal class SOAResult
        {
            public string Documento { get; set; }
            public string Nome { get; set; }
            public string NomeSocial { get; set; }
            public string NomeMae { get; set; }
            public string DataNascimento { get; set; }
            public string Escolaridade { get; set; }
            public string Sexo { get; set; }
            public string SituacaoRFB { get; set; }
            public string ProtocoloRFB { get; set; }
            public string DigitoVerificador { get; set; }
            public DateTime DataConsultaRFB { get; set; }
            public Endereco[] Enderecos { get; set; }
            public Telefone[] Telefones { get; set; }
            public EmailProp[] Emails { get; set; }
            public object[] Participacoes { get; set; }
            public string AtividadeProfissional { get; set; }
            public string RendaPresumida { get; set; }
            public string Cargo { get; set; }
            public string Mensagem { get; set; }
            public bool Status { get; set; }
            public Transacao Transacao { get; set; }
        }

        internal class EmailProp
        {
            public string Email { get; set; }
        }

        internal class Transacao
        {
            public bool Status { get; set; }
            public string CodigoStatus { get; set; }
            public string CodigoStatusDescricao { get; set; }
        }

        internal class Endereco
        {
            public int Tipo { get; set; }
            public string Logradouro { get; set; }
            public string Numero { get; set; }
            public string Complemento { get; set; }
            public string Bairro { get; set; }
            public string Cidade { get; set; }
            public string Estado { get; set; }
            public string CEP { get; set; }
            public Geolocalizacao GeoLocalizacao { get; set; }
            public DateTime DataAtualizacao { get; set; }
            public int CodigoIBGE { get; set; }
        }

        internal class Geolocalizacao
        {
            public float Latitude { get; set; }
            public float Longitude { get; set; }
            public string PlusCodes { get; set; }
        }

        internal class Telefone
        {
            public int TipoTelefone { get; set; }
            public string Numero { get; set; }
            public DateTime DataAtualizacao { get; set; }
        }

        internal class SoaSaldoResult
        {
            public bool Sucesso { get; set; }
            public decimal Saldo { get; set; }
        }
    }

    public class SoaWebServicesGatewayConfigs
    {
        public string EmailAcesso { get; set; }
        public string Senha { get; set; }
        public string EndPointTemplate { get; set; }
        public string SaldoEndPointTemplate { get; set; }


        #region Implementation of IGatewayConfig

        public bool Ativo { get; set; }
        public decimal CustoConsulta { get; set; }

        #endregion
    }
}
