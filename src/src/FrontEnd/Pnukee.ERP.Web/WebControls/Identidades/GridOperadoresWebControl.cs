using System.Collections;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Web.Models.Identidades;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls
{
    public class GridOperadoresWebControl : GridWebControlBase
    {
        private int _THQuant;
        public GridOperadorItem[] Operadores { get; }



        public GridOperadoresWebControl(GridOperadorItem[] Operadores) : base(true, false, false)
        {
            this.Operadores = Operadores;
        }

        protected override IEnumerable ObterDadosDoGrid()
        {
            return Operadores;
        }

        protected override TBody CriarBody()
        {
            if (Operadores.SafeCount() == 0)
            {
                return CriarTBodyVazio();
            }

            return new TBody(CriarTRsDeOperadores());

        }

        private TR[] CriarTRsDeOperadores()
        {

            return Operadores.Select(x => new TR(CriarColunasDoOperador(x))).ToArray();

        }

        private TD[] CriarColunasDoOperador(GridOperadorItem Operador)
        {
            var Ret = new List<TD>
            {
                new(Operador.Nome)
            };

            return Ret.ToArray();

        }

        private TBody CriarTBodyVazio()
        {

            var Div = new WebControl("div", "text-center grid-empty-row");
            Div.Append("i", "fa-solid fa-triangle-exclamation d-block");
            Div.Append("span").InserirTexto("Não há operadores para exibição");

            var TD = new TD(Div)
            {
                Alinhamento = ColAlinhamentos.CENTRO,
                ColSpan = _THQuant
            };

            return new TBody(new[] { new TR(new[] { TD }) });

        }

        protected override THeader CriarHeader()
        {
            var THNome = new TH("Nome");
            var THs = new[] { THNome };


            _THQuant = THs.Length;
            return new THeader(new TableHeaderRow(THs));

        }

        protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            return DefaultConfigs;
        }

        public class GridOperadorItem : ObjetoNomeIndex, IOperador
        {
            public GridOperadorItem(IOperador Operador, OperadorInfo OperadorInfo)
            {
                this.Assign(Operador);
            }


        }


    }
}
