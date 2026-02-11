using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Models.Identidades;
using Pnukee.ERP.Web.Pages;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;

namespace Pnukee.ERP.Web.WebControls
{
    public class UserInfoMenuWebControl : WebControl
    {

        private readonly IUrlAssetsMapper _UrlMapper;


        public UserInfoMenuWebControl(ISessao Sessao, IUrlAssetsMapper UrlMapper) : base("li")
        {
            this.Sessao = Sessao as Sessao;
            _UrlMapper = UrlMapper;

            this.Operador = Sessao?.Operador;
        }

        public Operador Operador { get; }
        public Sessao Sessao { get; }
        protected override void ContruirComponente()
        {
            if (Sessao is null) return;

            this.AddClass("nav-item nav-item-dropdown-lg dropdown");
            var A = this.Append("a",
                "navbar-nav-link align-items-center rounded p-1",
                new[]
                {
                    new TagAttribute("data-bs-toggle", "dropdown"),
                    new TagAttribute("href", "#")
                });

            var D = A.Append("div", "status-indicator-container");
            D.Append("img", "w-32px h-32px rounded", new TagAttribute("src", this.ObterAvatarLink()));
            D.Append("span", "status-indicator bg-success");
            A.Append("span", "d-none d-lg-inline-block mx-lg-2").InserirTexto(this.Operador.Nome.PCase());


            this.CriarMenu();

        }

        private string ObterAvatarLink()
        {
            var BGCor = "0383ff";
            var FGCor = "FFFFFF";


            switch (Sessao.ClasseDeAcesso)
            {
                case ClassesDeAcesso.INDEFINIDO:
                    BGCor = "999999";
                    FGCor = "FFFFFF";
                    break;

                case ClassesDeAcesso.NORMAL:
                    BGCor = "00A09D";
                    FGCor = "FFFFFF";
                    break;
                //case PerfisDeOperador.SUPERVISOR:
                //    BGCor = "FFA500";
                //    FGCor = "FFFFFF";
                //    break;
                //case PerfisDeOperador.ADMINISTRADOR:
                //    BGCor = "990000";
                //    FGCor = "FFFFFF";
                //    break;
                case ClassesDeAcesso.OPERACIONAL:
                    BGCor = "482587";
                    FGCor = "FFFFFF";
                    break;
                case ClassesDeAcesso.TECNICO:
                    BGCor = "FF0000";
                    FGCor = "FFFFFF";
                    break;
            }




            var PrimeiraLetra = Operador.Nome.Substring(0, 1).ToUpperInvariant();
            var SegundaLetra = "%20";

            var Nomes = Operador.Nome.Split(StringEx.Space(1));

            if (Nomes.Length > 1)
            {
                SegundaLetra = Nomes[1].Substring(0, 1).ToUpperInvariant();
            }

            return _UrlMapper.MapAsset($"/avatar.jpg?u={Operador.RegistroID}&d={PrimeiraLetra}{SegundaLetra}{BGCor}{FGCor}");


        }

        private void CriarMenu()
        {

            var DivMenu = this.Append("div", "dropdown-menu dropdown-menu-end", new TagAttribute("data-bs-popper", "static"));


            //Menu Simples
            //var LinkPerfil = DivMenu.Append("a", "dropdown-item", new TagAttribute("href", "/identidades/"));
            //LinkPerfil.Append("i", "fa-regular fa-lock me-2");
            //LinkPerfil.InserirTexto("Trocar Senha");

            //DivMenu.Append("a", "dropdown-item", new TagAttribute("href", "#")).InserirTexto("Menu 2");

            ////Menu Com Badge
            //var ABadge = DivMenu.Append("a", "dropdown-item", new TagAttribute("href", "#")).InserirTexto("Menu 3");
            //ABadge.Append("span", "badge badge-primary badge-pill ml-auto").InserirTexto("2");

            //Menu Divider
            // DivMenu.Append("div", "dropdown-divider");
            var LinkLogoff = DivMenu.Append("a", "dropdown-item", new TagAttribute("href", "/logoff"));
            LinkLogoff.Append("i", "fa-light fa-power-off me-2");
            LinkLogoff.InserirTexto("Sair");
        }

    }
}
