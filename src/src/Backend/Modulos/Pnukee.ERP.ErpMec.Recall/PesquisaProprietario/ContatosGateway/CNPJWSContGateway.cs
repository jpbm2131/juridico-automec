using Newtonsoft.Json;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Gerais;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Contatos;
using Pnukee.Framework.Net.Cadastal.Docs;
using Pnukee.Framework.Net.Cadastal.Locais;
using Pnukee.Framework.Net.Web;

namespace Pnukee.ERP.ErpMec.Recall.PesquisaProprietario
{
    internal class CNPJWSContGateway : ContatosInfoGateway
    {
        private CNPJWSGatewayConfigs _APIConfigs;
        public CNPJWSGatewayConfigs APIConfigs => _APIConfigs ??= base.CriarConfigs<CNPJWSGatewayConfigs>();

        public CNPJWSContGateway(LoggerManager LogManager, APIConfigsContainer[] Configs) : base(LogManager, Configs)
        {
        }

        #region Overrides of APIGatewayBase

        protected override bool ChecarAtivo()
        {
            return APIConfigs.Ativo;
        }

        public override string Nome => "CNPJWS";

        #endregion

        #region Overrides of ContatosInfoGateway

        protected override RetornoDeOperacao<ProprietarioScanInfo> PesquisarProprietarioPeloUDoc(UDoc UDoc)
        {


            if (UDoc.Tipo != UDocTipos.CNPJ)
            {
                Log.AddVar("UDoc", UDoc.ToString()).Debug($"O Gateway {this.Nome:Gateway} não processa CPF.");
                return new RetornoDeOperacao<ProprietarioScanInfo>(new ProprietarioScanInfo());
            }

            var Endpoint = APIConfigs.EndPointTemplate.Replace("{CNPJ}", UDoc.ToString(false).SomenteNumeros());
            var Url = new Uri(Endpoint);

            var RI = new RequestInfo(Url, HttpGetMetodos.GET);
            if (!_APIConfigs.Token.IsNullOrEmpty())
            {
                RI.Headers.Add("x_api_token", _APIConfigs.Token);
            }

            var RetPesquisa = Url.Get(RI);
            if (!RetPesquisa)
            {
                Log.AddVar("Gateway Configs", this.APIConfigs).ToError(RetPesquisa.Exception, $"Ocorreu um erro consultando a o Gateway {this.Nome:Gateway}.");
                return RetPesquisa.To<ProprietarioScanInfo>();
            }

            try
            {
                var Retorno = JsonConvert.DeserializeObject<ResultadoDaPesquisaCNPJWS>(RetPesquisa.Retorno);
                return ExtrairProprietarioScanInfo(UDoc, RetPesquisa.Retorno, Retorno);
            } catch (Exception e)
            {
                Log.AddVar("Gateway Configs", this.APIConfigs)
                    .AddVar("Retorno da API", RetPesquisa.Retorno)
                    .AddVar("UDoc", UDoc.ToString())
                    .ToError(e, $"Ocorreu um erro ao converter do os dados do gateway para objeto padrão no Gateway de consulta de contatos {this.Nome:Gateway}.");
                return new RetornoDeOperacao<ProprietarioScanInfo>(new ERPException("Ocorreu um erro ao converter os dados do gateway para objeto padrão no Gateway de contato.", e));
            }


        }

        private RetornoDeOperacao<ProprietarioScanInfo> ExtrairProprietarioScanInfo(UDoc UDoc, string RetornoRaw, ResultadoDaPesquisaCNPJWS RetornoDaAPI)
        {
            try
            {
                return new RetornoDeOperacao<ProprietarioScanInfo>(new ProprietarioScanInfo()
                {
                    APIResult = new APIResultInfo(UDoc.ToString(false), PesquisaAPIKeyTipos.UDOC)
                    {
                        Consulta = RetornoRaw
                    },
                    CustoPesquisa = _APIConfigs.CustoConsulta,
                    Proprietario = ExtrairProprietario(RetornoDaAPI, UDoc),

                });
            } catch (Exception e)
            {
                this.Log.ToError(e, $"Ocorreu um erro efetuando parse dos dados do gateway {this.Nome:Gateway}");
                return new RetornoDeOperacao<ProprietarioScanInfo>(new ERPException($"Ocorreu um erro efetuando parse dos dados do gateway {this.Nome}", e));
            }


        }

        private Proprietario ExtrairProprietario(ResultadoDaPesquisaCNPJWS RetornoDaAPI, UDoc UDoc)
        {

            return new Proprietario()
            {
                Contatos = ExtrairContatos(RetornoDaAPI),
                Enderecos = ExtrairEnderecos(RetornoDaAPI),
                UDoc = UDoc,
                Nome = RetornoDaAPI.razao_social.PCase()
            };

        }

        private EnderecoDeProprietario[] ExtrairEnderecos(ResultadoDaPesquisaCNPJWS RetornoDaAPI)
        {
            var E = RetornoDaAPI.estabelecimento;
            return new[]
            {
                new EnderecoDeProprietario()
                {
                    Bairro = E.bairro,
                    CEP = E.cep,
                    Cidade = E.cidade?.ToString().PCase(),
                    Complemento = E.complemento?.ToString().PCase(),
                    Endereco = E?.logradouro.PCase() + ", " + E?.numero,
                    UF = UFs.ObterSigla(E.estado.sigla)
                }
            };

        }

        private Contatos ExtrairContatos(ResultadoDaPesquisaCNPJWS RetornoDaAPI)
        {
            var Contatos = new Contatos();
            if (RetornoDaAPI.estabelecimento.email is not null && !RetornoDaAPI.estabelecimento.email.ToString().IsNullOrEmpty())
            {
                if (Email.Validar(RetornoDaAPI.estabelecimento.email.ToString()))
                {
                    Contatos.Emails = new[]
                    {
                        new RegistroDeEmail()
                        {
                            Email = RetornoDaAPI.estabelecimento.email.ToString().ToLowerInvariant()
                        }
                    };
                }
            }

            var Fone1 = RetornoDaAPI.estabelecimento.ddd1.Ou(string.Empty) + RetornoDaAPI.estabelecimento.telefone1.Ou(string.Empty);
            var Fone2 = RetornoDaAPI.estabelecimento.ddd2.Ou(string.Empty) + RetornoDaAPI.estabelecimento.telefone2.Ou(string.Empty);

            var FL = new List<string>();

            if (Telefone.Validar(Fone1))
            {
                FL.Add(Fone1);
            }

            if (Telefone.Validar(Fone2))
            {
                FL.Add(Fone2);
            }

            Contatos.Telefones = FL.Select(x => new RegistroDeTelefone(x.SomenteNumeros())).ToArray();

            return Contatos;

            #endregion
        }

        public class CNPJWSGatewayConfigs
        {
            public string Token { get; set; }
            public string EndPointTemplate { get; set; }


            #region Implementation of IGatewayConfig

            public bool Ativo { get; set; }
            public decimal CustoConsulta { get; set; }

            #endregion
        }



        public class ResultadoDaPesquisaCNPJWS
        {
            public string cnpj_raiz { get; set; }
            public string razao_social { get; set; }
            public string capital_social { get; set; }
            public string responsavel_federativo { get; set; }
            public DateTime atualizado_em { get; set; }
            public Porte porte { get; set; }
            public Natureza_Juridica natureza_juridica { get; set; }
            public Qualificacao_Do_Responsavel qualificacao_do_responsavel { get; set; }
            public Socio[] socios { get; set; }
            public object simples { get; set; }
            public Estabelecimento estabelecimento { get; set; }
        }

        public class Porte
        {
            public string id { get; set; }
            public string descricao { get; set; }
        }

        public class Natureza_Juridica
        {
            public string id { get; set; }
            public string descricao { get; set; }
        }

        public class Qualificacao_Do_Responsavel
        {
            public int id { get; set; }
            public string descricao { get; set; }
        }

        public class Estabelecimento
        {
            public string cnpj { get; set; }
            public Atividades_Secundarias[] atividades_secundarias { get; set; }
            public string cnpj_raiz { get; set; }
            public string cnpj_ordem { get; set; }
            public string cnpj_digito_verificador { get; set; }
            public string tipo { get; set; }
            public string nome_fantasia { get; set; }
            public string situacao_cadastral { get; set; }
            public string data_situacao_cadastral { get; set; }
            public string data_inicio_atividade { get; set; }
            public object nome_cidade_exterior { get; set; }
            public string tipo_logradouro { get; set; }
            public string logradouro { get; set; }
            public string numero { get; set; }
            public object complemento { get; set; }
            public string bairro { get; set; }
            public string cep { get; set; }
            public string ddd1 { get; set; }
            public string telefone1 { get; set; }
            public string ddd2 { get; set; }
            public string telefone2 { get; set; }
            public string ddd_fax { get; set; }
            public string fax { get; set; }
            public object email { get; set; }
            public object situacao_especial { get; set; }
            public object data_situacao_especial { get; set; }
            public Atividade_Principal atividade_principal { get; set; }
            public Pais pais { get; set; }
            public Estado estado { get; set; }
            public Cidade cidade { get; set; }
            public object motivo_situacao_cadastral { get; set; }
            public Inscricoes_Estaduais[] inscricoes_estaduais { get; set; }
        }

        public class Atividade_Principal
        {
            public string id { get; set; }
            public string secao { get; set; }
            public string divisao { get; set; }
            public string grupo { get; set; }
            public string classe { get; set; }
            public string subclasse { get; set; }
            public string descricao { get; set; }
        }

        public class Pais
        {
            public string id { get; set; }
            public string iso2 { get; set; }
            public string iso3 { get; set; }
            public string nome { get; set; }
            public string comex_id { get; set; }
        }

        public class Estado
        {
            public int id { get; set; }
            public string nome { get; set; }
            public string sigla { get; set; }
            public int ibge_id { get; set; }
        }

        public class Cidade
        {
            public int id { get; set; }
            public string nome { get; set; }
            public int ibge_id { get; set; }
            public string siafi_id { get; set; }
        }

        public class Atividades_Secundarias
        {
            public string id { get; set; }
            public string secao { get; set; }
            public string divisao { get; set; }
            public string grupo { get; set; }
            public string classe { get; set; }
            public string subclasse { get; set; }
            public string descricao { get; set; }
        }

        public class Inscricoes_Estaduais
        {
            public string inscricao_estadual { get; set; }
            public bool ativo { get; set; }
            public DateTime atualizado_em { get; set; }
            public Estado1 estado { get; set; }
        }

        public class Estado1
        {
            public int id { get; set; }
            public string nome { get; set; }
            public string sigla { get; set; }
            public int ibge_id { get; set; }
        }

        public class Socio
        {
            public string cpf_cnpj_socio { get; set; }
            public string nome { get; set; }
            public string tipo { get; set; }
            public string data_entrada { get; set; }
            public string cpf_representante_legal { get; set; }
            public object nome_representante { get; set; }
            public string faixa_etaria { get; set; }
            public DateTime atualizado_em { get; set; }
            public string pais_id { get; set; }
            public Qualificacao_Socio qualificacao_socio { get; set; }
            public object qualificacao_representante { get; set; }
        }

        public class Qualificacao_Socio
        {
            public int id { get; set; }
            public string descricao { get; set; }
        }


    }
}
