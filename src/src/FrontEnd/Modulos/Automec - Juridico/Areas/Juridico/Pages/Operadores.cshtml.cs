using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Pnukee.ERP.Core.Converters;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.ERP.Web.Bundlers;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Models.Identidades;
using Pnukee.ERP.Web.Modulos.Automec.Juridico.Models;
using Pnukee.ERP.Web.Pages;
using Pnukee.ERP.Web.WebControls;
using Pnukee.ERP.Web.WebControls.Form;
using Pnukee.ERP.Web.WebControls.Headers;

namespace Pnukee.ERP.Web.Modulos.Automec.Juridico.Areas.Juridico.Pages
{
    public class OperadoresJuridicoModel : ERPPageLayout
    {
        public OperadoresJuridicoModel(Sistema.Sistema Sistema, BundleTable Bundlers, ISessao Sessao, IFrontConfigs JSConfigs, IMenuCache MenuCache) : base(Sistema, Bundlers, Sessao, JSConfigs, MenuCache)
        {
        }

        public void OnGet()
        {
            this.SetarLicenciamento();
            this.SetarGridOperadores();
            this.SetarPerfisEPermissoes();
            this.SetarPageJS();


        }

        private void SetarPageJS()
        {

            var JSettings = new JsonSerializerSettings()
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };

            var SB = new StringBuilder();
            SB.Append("<script>");
            SB.Append("const PageInfo = {");
            SB.Append("licenciamento: ");
            SB.Append(JsonConvert.SerializeObject(this.Licenciamento, JSettings));
            SB.Append("};");
            SB.Append("</script>");

            this.PageScript = new LiteralWebControl(SB.ToString());

        }

        public LiteralWebControl PageScript { get; set; }

        private void SetarGridOperadores()
        {
            var OperadoresRet = ObterAPIItem<OperadorDeModulo[]>("/juridico/acesso/operadores", 1, new EnumInfoToEnumJsonConverter<ClassesDeAcesso>());
            if (!OperadoresRet)
            {
                if (!OperadoresRet)
                    Log.Error(OperadoresRet.Exception, "Ocorreu um erro na obtenção de operadores do módulo.");
                this.GridOperadores = new GridOperadores(null);
                this.GridOperadores.ShowErro();
                this.ErroLicsCalc = true;
                return;
            }

            this.GridOperadores = new GridOperadores(OperadoresRet.Retorno);

        }

        private void SetarLicenciamento()
        {

            var LicsRet = ObterAPIItem<LicenciamentoOperadores>("/juridico/acesso/licenciamento", 1);
            if (!LicsRet)
            {
                this.ErroLicsCalc = true;
                return;
            }

            this.Licenciamento = LicsRet.Retorno;
            var Lics = this.Licenciamento;
            byte Percent = 0;

            if (Lics.Totais > 0 && Lics.EmUso > 0)
            {
                var Calc = Math.Round(Lics.EmUso / (double)Lics.Totais * 100, 0);
                if (Calc > 100) Calc = 100;
                if (Calc < 0) Calc = 0;

                Percent = Convert.ToByte(Calc);
            }


            PBLics = new ProgressBarWebControl(Percent, ObterPBCor(Percent))
            {
                PreTexto = "Em uso: " + Lics.EmUso,
                PosTexto = "Total: " + Lics.Totais,
                ID = "pbLics"
            };
        }

        public LicenciamentoOperadores Licenciamento { get; set; }

        private string ObterPBCor(byte Percent)
        {
            if (Percent < 50) return "";
            if (Percent < 75) return "bg-warning";

            return "bg-danger";

        }


        private void SetarPerfisEPermissoes()
        {

            this.PermissoesWebControl1 = new PermissoesWebControl(Sistema.ObterPermissoesDoSistema(), "Jurídico");
            this.PermissoesWebControl2 = new PermissoesWebControl(Sistema.ObterPermissoesDoSistema(), "Jurídico");
            this.PermissoesWebControl3 = new PermissoesWebControl(Sistema.ObterPermissoesDoSistema(), "Jurídico");

            var PerfisRet = ObterAPIItem<PerfilDeOperador[]>("/juridico/acesso/perfis", 1);
            if (!PerfisRet)
            {
                Log.ToError(PerfisRet.Exception, $"Erro carregando perfis de operadores");
                this.ErroCarregandoPerfis = true;
            }

            this.PerfisGrid = new PerfisGridWebControl(PerfisRet.Retorno)
            {
                ID = "GridPerfis"
            };

            this.SetarPerfilsOptions(PerfisRet.Retorno);

        }

        private void SetarPerfilsOptions(PerfilDeOperador[] Perfis)
        {

            var SB = new StringBuilder();

            foreach (var Perfil in Perfis)
            {
                var Opt = new OptionWebControl(Perfil.Nome, Perfil.RegistroID.ToString());
                Opt.AddAttribute("data-admin", Perfil.PerfilAdmin ? "1" : "0");
                Opt.AddAttribute("data-registro-id", Perfil.RegistroID.ToString());
                Opt.AddAttribute("data-permissoes", string.Join(',', Perfil.Permissoes));
                SB.AppendLine(Opt.Render());
            }

            this.PerfisOptions = SB.ToString();
        }

        public bool ErroCarregandoPerfis { get; set; }




        #region Overrides of ERPPageAuth

        protected override bool ConfirmarAcessoPermitido()
        {
            return Sessao.ChecarPermissao("juridico-mgr-operadores");
        }

        #endregion

        #region Overrides of ERPPageLayout

        protected override SimpleHeaderWebControl ObterHeaderControl()
        {
            return new SimpleHeaderWebControl(new SimpleHeaderParams("Operadores e Permissões", "juridico/Operadores", "fa-light fa-users", null));
        }

        protected override Guid ObterMenuID()
        {
            return new Guid("59b41d30-7ca7-4493-98c1-084ac2bc3c18");
        }



        #endregion

        public PermissoesWebControl PermissoesWebControl1 { get; set; }
        public PermissoesWebControl PermissoesWebControl2 { get; set; }
        public PermissoesWebControl PermissoesWebControl3 { get; set; }

        public PerfisGridWebControl PerfisGrid { get; set; }
        public ProgressBarWebControl PBLics;


        /// <summary>
        /// Ocorrencia de erros na obtenção do licenciamento
        /// </summary>
        public bool ErroLicsCalc { get; set; }

        public GridOperadores GridOperadores { get; set; }
        public string PerfisOptions { get; set; }
    }
}
