using System.Collections;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.WebControls
{
    public class TabelaDeArquivosWebControl : GridWebControlBase
    {
        public delegate void CriandoRowEventHandler(object sender, RowEventArgs e);

        public event CriandoRowEventHandler CriandoRow;


        protected virtual void RaiseEventCriandoRow(TR Row, IArquivoModel Arquivo)
        {
            CriandoRow?.Invoke(this, new RowEventArgs(Row, Arquivo));
        }
        public TabelaDeArquivosWebControl(IArquivoModel[] Arquivos) : base(false, false, false)
        {
            this.Arquivos = Arquivos ?? Array.Empty<IArquivoModel>();
        }

        #region Overrides of GridWebControlBase

        public IArquivoModel[] Arquivos { get; set; }
        public bool PermiteDownload { get; set; }
        public bool PermiteDelete { get; set; }
        protected override IEnumerable ObterDadosDoGrid()
        {
            return Arquivos;
        }

        protected override TBody CriarBody()
        {
            var TRs = new List<TR>();
            foreach (var Arquivo in Arquivos)
            {

                var TD1 = new TD(new WebControl("span", "js-file-data").InserirTexto(Arquivo.Data.ToString("g")));
                var TD2 = new TD(CriarArquivoControl(Arquivo));
                var TD3 = new TD(new WebControl("span", "js-file-operador", new TagAttribute("data-operador-id", Arquivo.Operador.RegistroID.ToString())).InserirTexto(Arquivo.Operador?.Nome ?? "Não Disponível"));

                var DownloadBtn = new ActionButtonWebControl("fa-sharp fa-circle-down", "download");
                var DelBtn = new DeleteActionButton();

                if (!PermiteDownload)
                {
                    DownloadBtn = new ActionButtonWebControl("fa-solid fa-lock", "download")
                    {
                        Disabled = true
                    };
                }

                DelBtn.Disabled = !PermiteDelete;


                var ActBtns = new ActionButtonsWebControl(DownloadBtn, DelBtn);
                var TD4 = new TD(ActBtns);

                var TR = new TR(TD1, TD2, TD3, TD4);
                TR.AddAttribute(new TagAttribute("data-registro-id", Arquivo.RegistroID.ToString()));
                TR.AddAttribute(new TagAttribute("data-tamanho", Arquivo.Tamanho.ToString()));

                RaiseEventCriandoRow(TR, Arquivo);

                TRs.Add(TR);
            }
            return new TBody(TRs.ToArray());

        }



        private WebControl CriarArquivoControl(IArquivoModel Arquivo)
        {
            var Container = new WebControl("div");
            Container.Append("i", "fa-regular fa-file me-2");
            Container.Append("span", "js-file-nome").InserirTexto(Arquivo.Nome);

            return Container;


        }

        protected override THeader CriarHeader()
        {
            var THs = new[]
            {
                new TH("Data"),
                new TH("Arquivo"),
                new TH("Por"),
                TH.Vazia,

            };
            return new THeader(new TableHeaderRow(THs));
        }

        protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            DefaultConfigs.ZebradoLinhas = true;
            DefaultConfigs.MensagemVazia = "Nenhum arquivo anexado ao processo";
            DefaultConfigs.Hover = PermiteDownload;
            return DefaultConfigs;
        }

        #endregion


    }

    public class RowEventArgs
    {
        public RowEventArgs(TR Row, IArquivoModel Arquivo)
        {
            this.Row = Row;
            this.Arquivo = Arquivo;
        }
        public TR Row { get; }
        public IArquivoModel Arquivo { get; }
    }
}
