using System.Collections;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Pnukee.ERP.Web.Models.Identidades;


namespace Pnukee.ERP.Web.WebControls
{
    public class GridOperadores : GridWebControlBase
    {
        public OperadorDeModulo[] Operadores { get; }

        public GridOperadores(OperadorDeModulo[] Operadores) : base(false, true, false)
        {
            this.Operadores = Operadores;
        }

        #region Overrides of GridWebControlBase

        protected override IEnumerable ObterDadosDoGrid()
        {
            return this.Operadores;
        }

        protected override TBody CriarBody()
        {
            var TRs = new List<TR>();

            var JsonOpts = new JsonSerializerSettings()
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };
            foreach (var Operador in Operadores)
            {
                var TDNome = new TD(Operador.Nome, ColAlinhamentos.ESQUERDA);

                var Json = JsonConvert.SerializeObject(Operador, JsonOpts);
                TDNome.Append("input", null, new[]
                {
                    new TagAttribute("type", "hidden"),
                    new TagAttribute("value", Json)
                });


                var TR = new TR(TDNome);
                TR.AddAttribute(new TagAttribute("data-registro-id", Operador.RegistroID.ToString()));

                var PerfilID = Operador.PerfilAssociado?.RegistroID ?? 0;


                TR.AddAttribute(new TagAttribute("data-perfil-id", PerfilID.ToString()));
                TRs.Add(TR);
            }

            return new TBody(TRs.ToArray());

        }

        protected override THeader CriarHeader()
        {
            return new THeader(
                new TableHeaderRow(
                    new TH(
                        new WebControl(
                            "input",
                            "form-control form-control-sm js-operador-search",
                            new[]
                            {
                                new TagAttribute("type", "search"),
                                new TagAttribute("placeholder", "Localizar Operador")
                            })))
                {
                    CssClass = "th-search"
                });
        }

        protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            return DefaultConfigs;
        }

        #endregion


    }
}
