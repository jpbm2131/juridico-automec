using System.Collections;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls
{
    public abstract class GridWebControlBase : WebControl
    {



        public GridWebControlBase(bool Responsible, bool Scrollable, bool Framed, bool ExibirErro = false) :
            base((Responsible || Scrollable || Framed) ? "div" : "table", GridWebControlBase.ObterContainerCss(Responsible, Scrollable, Framed))
        {
            this.Responsible = Responsible;
            this.Scrollable = Scrollable;
            this.Framed = Framed;
            this.ExibirErro = ExibirErro;
        }

        private static string ObterContainerCss(bool Responsible, bool Scrollable, bool Framed)
        {

            if (!Responsible && !Scrollable && !Framed)
            {
                return "table";
            }

            var Ret = Responsible ? "table-responsible " : string.Empty;
            Ret += Scrollable ? "table-scrollable " : string.Empty;
            Ret += Framed ? "border rounded " : string.Empty;

            return Ret.Trim();
        }

        public bool Responsible { get; }
        public bool Scrollable { get; }
        public bool Framed { get; }
        public bool ExibirErro { get; }

        protected override void ContruirComponente()
        {

            this.Configs = DefinirConfigs(new GridConfigs()) ?? new GridConfigs();

            if (this.ShowingErro || this.ExibirErro)
            {
                if (Responsible || Scrollable || Framed)
                {
                    this.Append("span", "text-danger").InserirTexto(this.MensagemErro);
                } else
                {
                    this.Append("tbody").Append("tr").Append("td").Append("span", "text-danger").InserirTexto(this.MensagemErro.Ou("Ocorreu um erro carregando os dados da tabela."));
                }

                return;
            }


            var Container = (WebControl)this;

            if (this.Responsible || this.Scrollable)
            {
                Container = this.Append("table", "table");
            }

            var Header = CriarHeader();
            TBody Body;

            if (ObterDadosDoGrid().SafeCount() == 0)
            {
                Body = CriarBodyVazio(Header);
            } else
            {
                Body = CriarBody();
            }

            var Footer = CriarFooter();

            if (Header is null)
            {
                throw new InvalidOperationException("O Header é requerido para o grid");
            }

            if (Body is null)
            {
                throw new InvalidOperationException("O Body é requerido para o grid");
            }



            Container.Controls.Add(Header);
            Container.Controls.Add(Body);

            if (Footer is not null)
            {
                Container.Controls.Add(Footer);
            }



            DefinirEstilos(Container, Configs);

        }

        protected abstract IEnumerable ObterDadosDoGrid();


        public GridConfigs Configs { get; private set; }

        protected virtual TBody CriarBodyVazio(THeader Header)
        {

            var QuantCols = Header.Row.Colunas.Count();

            var Div = new WebControl("div", "empty-grid-wrap");

            Div.Append("i", this.Configs.IconeVazioCssClass);
            Div.Append("span").InserirTexto(this.Configs.MensagemVazia);

            var Col = new TD(Div)
            {
                ColSpan = QuantCols
            };

            var Row = new TR(new[] { Col });
            return new TBody(new[] { Row });

        }

        private void DefinirEstilos(WebControl Container, GridConfigs GridConfigs)
        {
            var THead = Container.Controls.Find(x => x.TagName.Equals("thead"))!;
            var TBody = Container.Controls.Find(x => x.TagName.Equals("tbody"))!;
            var THRow = THead?.Controls[0];

            if (GridConfigs.ZebradoLinhas) Container.AddClass("table-striped");
            if (GridConfigs.ZebradoColunas) Container.AddClass("table-striped-columns");
            if (GridConfigs.Hover) Container.AddClass("table-hover");

            switch (GridConfigs.Tamanho)
            {
                case TamanhosGrid.EXTRA_GRANDE:
                    Container.AddClass("table-xl");
                    break;
                case TamanhosGrid.GRANDE:
                    Container.AddClass("table-lg");
                    break;
                case TamanhosGrid.PEQUENO:
                    Container.AddClass("table-sm");
                    break;
                case TamanhosGrid.MINI:
                    Container.AddClass("table-xs");
                    break;
                default:
                    //Tamanho padrão nada adicionado
                    break;
            }


            if (GridConfigs.BordasEntreColunas & !GridConfigs.BordasDeLinhas) Container.AddClass("table-columned");
            if (GridConfigs.BordasEntreColunas & GridConfigs.BordasDeLinhas) Container.AddClass("table-bordered");
            if (!GridConfigs.BordasDeColunas & !GridConfigs.BordasDeLinhas) Container.AddClass("table-borderless");

            switch (GridConfigs.BordaHeader)
            {
                case BordasDeHeader.SOLIDA:
                    THRow?.AddClass("table-border-solid");
                    break;
                case BordasDeHeader.DUPLA:
                    THRow?.AddClass("border-double");
                    break;
                default:
                    //Borda padrão aplicada
                    break;
            }

        }

        protected virtual TFooter CriarFooter()
        {
            return null;
        }

        protected abstract TBody CriarBody();


        protected abstract THeader CriarHeader();

        protected abstract GridConfigs DefinirConfigs(GridConfigs DefaultConfigs);

        public void ShowErro(string Mensagem = null)
        {
            this.MensagemErro = Mensagem ??= "Não é possível exibir os dados no momento";
            this.ShowingErro = true;

        }

        public string MensagemErro { get; private set; }
        public bool ShowingErro { get; private set; }
    }
}
