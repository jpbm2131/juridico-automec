using System;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Core.Converters;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.Framework.Net.Web;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Pages
{
    public class ConvocacaoReportModel : ERPPageAuth
    {
        public IActionResult OnGet(int? VeiculoID)
        {

            var RetValidacao = ValidarChassiID(VeiculoID);
            if (RetValidacao is not null) return RetValidacao;

            this.Duracao = TimeSpan.FromTicks(Dados.Convocacao.DataFim.Ticks).Subtract(TimeSpan.FromTicks(Dados.Convocacao.DataInicio.Ticks)).Humanize(2);

            return Page();
        }

        public string Duracao { get; set; }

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

        public ConvocacaoReportModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs) : base(Sistema, Bundlers, Sessao, JSConfigs)
        {
        }

        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return true;
        }

        #endregion
    }
}
