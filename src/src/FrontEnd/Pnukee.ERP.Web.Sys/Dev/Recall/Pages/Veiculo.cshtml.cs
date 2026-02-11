using System;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Core.Converters;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.Sys.Dev.Recall.Code;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.Sys.Dev.Recall.WebControls;
using Pnukee.ERP.Web.WebControls;
using Pnukee.ERP.Web.WebControls.Headers;
using Pnukee.Framework.Net.Web;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Pages
{
    public class VeiculoModel : ERPPageLayout
    {
        public IActionResult OnGet(int? VeiculoID)
        {

            var RetValidacao = ValidarChassiID(VeiculoID);
            if (RetValidacao is not null) return RetValidacao;

            this.InserirPageScript();

            this.CriarGridsLogs();
            this.CriarContatos();
            this.CriarGridAgendamentos();
            this.CriarGridObs();
            this.Html.Header.BroadCrumb += "/" + this.Veiculo.Chassi;

            this.Html.Header = new ComplexHeaderWebControl(new ComplexHeaderParams(this.Html.Header, new LaddaButtoWebControl()
            {
                IconClass = "fa-solid fa-left",
                CorClass = "btn-light",
                Caption = "Voltar",
                TamanhoClass = "btn-sm",
                Link = $"/recall/{this.Dados.Recall.RegistroID}/veiculos"
            }));

            return Page();

        }

        private void CriarGridObs()
        {
            this.GridObs = new GridObservacoes(this.Dados.Observacoes);
        }

        private void CriarGridAgendamentos()
        {

            this.GridAgendamento = new GridAgendamentos(Dados.Agendamentos);

        }

        private void CriarGridsLogs()
        {

            this.GridLogsVeiculo = new GridLogsWebControl<StatusDeVeiculo>(Dados.Veiculo.Logs);

        }

        private void CriarContatos()
        {
            this.ContatosControls = Dados.Veiculo.Proprietarios.Select(x => new ContatoInfoWebControl(x)
            {
                ProprietarioAtualizado = Dados.Veiculo.ProprietarioAtualizado
            }).ToArray();
        }

        private void InserirPageScript()
        {

            //var JSettings = new JsonSerializerSettings()
            //{
            //    ContractResolver = new CamelCasePropertyNamesContractResolver()
            //};

            var SB = new StringBuilder();
            SB.Append("<script>");
            SB.Append("var PageInfo = {");

            if (this.Dados.ConvocacaoIniciada)
            {
                SB.Append("convocacaID: ");
                SB.Append(this.Dados.Convocacao.RegistroID);
                SB.Append(",");
            }

            SB.Append("chassiID: ");
            SB.Append(this.Veiculo.RegistroID);
            SB.Append(",");

            SB.Append("TelConfirmacoesPositivas:[");
            SB.Append(string.Join(',', StatusDeTelefoneHelper.ObterStatusDeConfirmacao().Select(x =>
            {
                var StatusData = StatusDeTelefoneHelper.TraduzirStatus(x);
                return $"{{Nome:'{StatusData.Value}',status:{StatusData.Key}}}";
            }).ToArray()));

            SB.Append("],");

            SB.Append("TelConfirmacoesNegativas:[");
            SB.Append(string.Join(',', StatusDeTelefoneHelper.ObterStatusDeInvalidacao().Select(x =>
            {
                var StatusData = StatusDeTelefoneHelper.TraduzirStatus(x);
                return $"{{Nome:'{StatusData.Value}',status:{StatusData.Key}}}";
            }).ToArray()));
            SB.Append("],");

            SB.Append("};");
            SB.Append("</script>");

            this.PageScript = new LiteralWebControl(SB.ToString());

        }

        private IActionResult ValidarChassiID(int? VeiculoID)
        {

            if (!VeiculoID.HasValue)
            {
                Log.Warning("Não foi passado o parâmetro VeiculoID");
                return Redirect("/");
            }

            var RetProc = ObterAPIItem<ConvocacaoModel>($"/recall/veiculo/{VeiculoID.Value}", 1,
                new EnumInfoToEnumJsonConverter<StatusDeConvocacao>(),
                new EnumInfoToEnumJsonConverter<StatusDeVeiculo>(),
                new EnumInfoToEnumJsonConverter<StatusDeProprietario>(),
                new EnumInfoToEnumJsonConverter<StatusDeEmailDeProprietario>(),
                new EnumInfoToEnumJsonConverter<StatusDeTelefoneDeProprietario>(),
                new EnumInfoToEnumJsonConverter<StatusDeAgendamento>(),
                new UDocJsonConverter()
            );

            if (!RetProc)
            {
                if (RetProc.Exception is RequestException Ex)
                {
                    if ((int)Ex.Status == 403)
                    {
                        Log.Warning("Não foi possível carregar os chassis do recall. Provavelmente problema de permissão");
                    } else if ((int)Ex.Status == 404)
                    {
                        Log.Warning("Convocação para o id " + VeiculoID.Value + " não localizado");
                    } else
                    {
                        Log.Error(RetProc.Exception, "Ocorreu um erro a requisição da convocação para o chassis #" + VeiculoID.Value);
                    }
                } else
                {
                    Log.Error(RetProc.Exception, "Não foi possível carregar os dados de convocação do chassi #" + VeiculoID.Value);
                }

                Log.Warning("A pagina será redirecionada para a listagem de recalls");
                return Redirect("/recall/");
            }


            this.Dados = RetProc.Retorno;

            return null;

        }

        public ConvocacaoModel Dados { get; set; }
        public Veiculo Veiculo => Dados.Veiculo;
        public WebControl PageScript { get; set; }
        public WebControl GridLogsVeiculo { get; set; }
        public ContatoInfoWebControl[] ContatosControls { get; set; }
        public GridAgendamentos GridAgendamento { get; set; }
        public WebControl GridObs { get; set; }

        public VeiculoModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }

        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return Sessao.ChecarPermissao("recall-operar");
        }

        #endregion

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Convocação de Recall", "Recall/Operacional/Chassi/", "fa-light fa-car-on", null));
        }

        protected override Guid ObterMenuID()
        {
            return new Guid("46511529-5a55-4bdd-875a-d719dcae365d");
        }

        #endregion
    }


}
