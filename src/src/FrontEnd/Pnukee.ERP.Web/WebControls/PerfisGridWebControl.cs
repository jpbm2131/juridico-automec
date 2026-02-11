using System.Collections;
using Pnukee.ERP.Interfaces.Modulos;

namespace Pnukee.ERP.Web.WebControls
{
    public class PerfisGridWebControl : GridWebControlBase
    {
        public PerfilDeOperador[] Perfis { get; }

        public PerfisGridWebControl(PerfilDeOperador[] Perfis) : base(false, true, false)
        {
            this.Perfis = Perfis;
        }

        #region Overrides of GridWebControlBase

        protected override IEnumerable ObterDadosDoGrid()
        {
            return Perfis;
        }

        protected override TBody CriarBody()
        {
            List<TR> TRs = new();
            foreach (var Perfil in Perfis)
            {
                var TDPerfil = new TD(new WebControl("span").InserirTexto(Perfil.Nome));
                TDPerfil.AddClass("js-perfil-nome");
                TDPerfil.Append("input", null, new[]
                {
                    new TagAttribute("type", "hidden"),
                    new TagAttribute("value", string.Join(',' ,Perfil.Permissoes)),
                });

                if (!Perfil.PerfilAdmin)
                {
                    TDPerfil.Append("input", "form-control form-control-sm d-none", new[]
                    {
                        new TagAttribute("type", "text"),
                        new TagAttribute("value", Perfil.Nome),
                        new TagAttribute("required", "required"),
                    });

                }
                var TDAct = new TD(this.CriarActionButtons(Perfil));

                var TR = new TR(TDPerfil, TDAct);

                if (Perfil.PerfilAdmin)
                {
                    TR.AddClass("tr-admin js-tr-admin");
                }
                TR.AddAttribute(new TagAttribute("data-admin", Perfil.PerfilAdmin ? "1" : "0"));
                TR.AddAttribute(new TagAttribute("data-registro-id", Perfil.RegistroID.ToString()));

                TRs.Add(TR);
            }

            return new TBody(TRs.ToArray());
        }

        private WebControl[] CriarActionButtons(PerfilDeOperador Perfil)
        {


            var Btns1 = new ActionButtonsWebControl(new EditActionButton()
            {
                Disabled = Perfil.PerfilAdmin
            }, new DeleteActionButton()
            {
                Disabled = Perfil.PerfilAdmin
            })
            {
                CssClass = "js-act-edit"
            };

            if (Perfil.PerfilAdmin)
            {
                return new WebControl[] { Btns1 };
            }

            var Btns2 = new ActionButtonsWebControl(new ConfirmActionButton(), new CancelActionButton())
            {
                CssClass = "d-none js-act-editing"
            };

            return new WebControl[] { Btns1, Btns2 };

        }

        protected override THeader CriarHeader()
        {

            var THeader = new THeader(TableHeaderRow.Gerar("Perfil", ""));
            THeader.CssClass = "d-none";
            return THeader;
        }

        protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            DefaultConfigs.Tamanho = TamanhosGrid.MINI;
            DefaultConfigs.ZebradoLinhas = false;
            return DefaultConfigs;
        }

        #endregion
    }
}
