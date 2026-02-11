using Pnukee.ERP.Interfaces.Seguranca;

namespace Pnukee.ERP.Web.WebControls
{
    public class PermissoesWebControl : WebControl
    {
        public PermissaoInfo[] Permissoes { get; }
        public string Grupo { get; }

        public PermissoesWebControl(PermissaoInfo[] Permissoes, string Grupo) : base("ul", "c-permissoes")
        {
            if (Permissoes is not null)
            {
                this.Permissoes = Permissoes.OrderBy(x => x.Nome).ToArray();
            }
            this.Grupo = Grupo;
        }


        protected override void ContruirComponente()
        {

            var SafeGrupo = this.Grupo ?? string.Empty;

            foreach (var Permissao in Permissoes)
            {
                if (!Permissao.Grupo.Equals(SafeGrupo, StringComparison.OrdinalIgnoreCase)) continue;
                this.CriarLI(Permissao);
            }

        }

        private void CriarLI(PermissaoInfo Permissao)
        {

            if (Permissao.Interna) return;
            if (!Permissao.Disponivel) return;

            var FormID = Guid.NewGuid().ToString().Replace("-", "");

            var LI = this.Append("li", "mb-2 pb-2");

            var DivSwitch = LI.Append("div", "form-check form-switch perm-switch");
            DivSwitch.Append("input", "form-check-input", new[]
            {
                new TagAttribute("type", "checkbox"),
                new TagAttribute("id", FormID),
                new TagAttribute("value", Permissao.Permissao)
            });
            DivSwitch.Append("label", "form-check-label", new TagAttribute("for", FormID)).InserirTexto(Permissao.Nome);

            LI.Append("div", "perm-desc").InserirTexto(Permissao.Descricao);

        }
    }
}
