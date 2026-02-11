namespace Pnukee.ERP.Web.WebControls
{
    internal class DropZoneWebControl : WebControl
    {
        private bool _PermiteMultiplos;

        public DropZoneWebControl() : base("div", "dropzone dz-clickable")
        {
            this.Mensagem = "Solte arquivos";
            this.PermiteMultiplos = true;
        }

        public DropZoneModes Mode { get; set; }
        public string Mensagem { get; set; }

        public bool PermiteMultiplos
        {
            get => _PermiteMultiplos;
            set
            {
                if (!value && this.Mensagem.Equals("Solte arquivos"))
                {
                    this.Mensagem = "Solte um arquivo";
                } else if (value && this.Mensagem.Equals("Solte um arquivo"))
                {

                    this.Mensagem = "Solte arquivos";
                }
                _PermiteMultiplos = value;
            }
        }

        protected override void ContruirComponente()
        {

            var Div = this.Append("div", "dz-default dz-message");
            var Btn = Div.Append("button", "dz-button").InserirTexto(this.Mensagem);

            Btn.Append("br");

            Btn.Append("span").InserirTexto("ou clique aqui");
            this.Append("div", "div-btn-ass").Append("button", "dz-button btn btn-primary btn-sm dz-btn-add js-dz-btn-add").InserirTexto("Adicionar Arquivo");

        }
    }

    public enum DropZoneModes
    {
        DECLARATIVO = 0,
        IMPERATIVO = 1
    }
}
