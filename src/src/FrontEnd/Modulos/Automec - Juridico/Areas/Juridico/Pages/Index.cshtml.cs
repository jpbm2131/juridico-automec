using Microsoft.AspNetCore.Mvc;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Modulos.Automec.Juridico.Models;
using Pnukee.ERP.Web.Modulos.Automec.Juridico.WebControls;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.WebControls.Headers;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Web;

namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.Areas.Juridico.Pages
{
    public class IndexModel : ERPPageLayout
    {
        public IActionResult OnGet()
        {

            var RetProcs = ObterAPIItem<ProcessoDeListagem[]>("/juridico/processos", 1);
            if (!RetProcs)
            {
                if (RetProcs.Exception is RequestException Ex)
                {
                    if ((int)Ex.Status == 403)
                    {
                        Log.Warning("Não foi possível carregar os processos. Provavelmente problema de permissão");
                    }
                    {
                        Log.Error(RetProcs.Exception, "Ocorreu um erro a requisição no carregamento dos processos.");
                    }

                } else
                {
                    Log.Error(RetProcs.Exception, "Ocorreu um erro a requisição no carregamento dos processos.");
                }

                return Redirect("/Erro500");
            }

            Log.Debug($"Encontrados {RetProcs.Retorno.SafeCount():TotalProcessos}.");
            TotalProcessos = "Processo".Pluralize("o", "os", RetProcs.Retorno.SafeCount(), true);
            this.GridProcessos = new GridProcessosWebControl(RetProcs.Retorno)
            {
                ID = "GridProcessos"
            };
            return Page();

        }

        public IndexModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }

        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return Sessao.ChecarPermissao("juridico-listar-processos");
        }

        #endregion

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Processos", "Jurídico/Processos", "fa-light fa-books", null));
        }

        protected override Guid ObterMenuID()
        {
            return new Guid("374fd477-79d0-4865-b436-19a0373fb7b6");
        }
        #endregion

        public GridProcessosWebControl GridProcessos { get; set; }
        public string TotalProcessos { get; set; }

    }
}
