using System;
using Pnukee.ERP.Core.Converters;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.Sys.Dev.Recall.Models;
using Pnukee.ERP.Web.Sys.Dev.Recall.WebControls;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Pages
{
    public class consultasModel : ERPPageLayout
    {
        private bool _UseMock;

        public void OnGet()
        {

            var EndPoint = $"/recall/admin/recall/consultas/extrato";

            if (_UseMock) this.MockRequest();
            var RetProc = ObterAPIItem<Models.ExtratoDeConsulta>(
                EndPoint, 1,
                new EnumInfoToEnumJsonConverter<TransacaoMonetariaTipo>()
            );
            if (!RetProc)
            {
                this.Log.AddVar("Endpoint", EndPoint).ToError(RetProc.Exception, $"Ocorreu um erro tentando obter o extrato de consultas");
                ExibirErroNoGrid();
                return;
            }

            this.Extrato = RetProc.Retorno;
            MontarGridExtrato();

        }

        private void MontarGridExtrato()
        {
            this.GridTransacoes = new GridExtratoDeConsultasWebControl(this.Extrato);

        }

        public ExtratoDeConsulta Extrato { get; set; }

        private void ExibirErroNoGrid()
        {
            this.GridTransacoes = GridExtratoDeConsultasWebControl.ExibirErro();
        }

        public consultasModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }

        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return Sessao.ChecarPermissao("recall_consultar_billings");
        }

        #endregion

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Consultas de Proprietários", "Recall/Consultas", "fa-light fa-radar", null));
        }

        protected override Guid ObterMenuID()
        {
            return new Guid("69b41d30-7ca7-4493-98c1-084ac2bc3c18");
        }
        #endregion

        public GridExtratoDeConsultasWebControl GridTransacoes { get; set; }
    }
}
