using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Juridico.Code
{
    internal class ReportBuilder
    {
        private readonly IObjetoFactory<TiposObjetosJuridicos> _ObjetoFactory;

        public ProcessoDeListagem[] Processos { get; }

        public ReportBuilder(ProcessoDeListagem[] Processos, IObjetoFactory<TiposObjetosJuridicos> ObjetoFactory)
        {
            _ObjetoFactory = ObjetoFactory;
            this.Processos = Processos;
        }

        public string GerarHtml()
        {
            var Html = CriarHtml();
            Html.Controls.Add(CriarHeader());
            Html.Controls.Add(CriarBody());

            var SB = new StringBuilder();
            SB.Append("<!DOCTYPE html>");
            SB.Append(Html.Render());
            return SB.ToString();
        }

        private WebControl CriarBody()
        {
            var Body = new WebControl("body");
            Body.Controls.Add(ObterBodyHeader());
            var Main = Body.Append("main");

            var Table = Main.Append("table");
            Table.Append("tr");
            Table.Append("th").InserirTexto("Processo");
            Table.Append("th").InserirTexto("Parte");
            Table.Append("th").InserirTexto("Comarca");
            Table.Append("th").InserirTexto("Natureza");
            Table.Append("th", "wvc").InserirTexto("Valor da Causa");
            Table.Append("th").InserirTexto("Unidade");
            Table.Append("th").InserirTexto("Probabilidade");
            Table.Append("th").InserirTexto("Resultado");

            var TBody = Table.Append("tbody");

            CriarGrid(TBody);

            return Body;
        }

        private WebControl ObterBodyHeader()
        {
            var QuantProcs = "Nenhum processo cadastrado";

            if (Processos.SafeCount() > 0)
            {
                if (Processos.Length == 1)
                {
                    QuantProcs = "1 processo cadastrado";
                } else
                {
                    QuantProcs = $"{Processos.Length} processos cadastrados";
                }
            }

            var Header = new WebControl("header");

            Header.Append("div").Append("img", null, new TagAttribute("src", "data:image/svg+xml;base64,PHN2ZyBpZD0iTGF5ZXJfMSIgZGF0YS1uYW1lPSJMYXllciAxIiB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAxMjQ5LjE1IDM0Mi45MSI+DQogICAgPGRlZnM+DQogICAgICAgIDxzdHlsZT4uY2xzLTF7ZmlsbDojNGI2MzgyO30uY2xzLTJ7ZmlsbDojOWUwMDA3O308L3N0eWxlPg0KICAgIDwvZGVmcz4NCiAgICA8cGF0aCBjbGFzcz0iY2xzLTEiIGQ9Ik0zMjYuMywzMDMuMjVsLTE2Ljg2LDM5LjY2SDE3Mi42OEwyNDIuNDMsMTc4LjhIMzc5LjE5bC0xNi44NywzOS42NkgyNzAuMjNsLTEwLjk0LDI1Ljc2aDgxLjgzTDMyNywyNzcuNUgyNDUuMTZsLTEwLjk0LDI1Ljc1WiIvPg0KICAgIDxwYXRoIGNsYXNzPSJjbHMtMSIgZD0iTTM5Ny4xOSwxNzguOGgxMTRxMTUuNzIsMCwyMS44OCwxMC45NHQtLjQ1LDI2LjQ0bC0xNS4wNSwzNS41NmE2OS4xLDY5LjEsMCwwLDEtMjAuMTcsMjYuMzNxLTEzLjU2LDExLjA2LTMyLjk0LDExLjA1aC0uOTFsMTkuODMsNTMuNzlINDMyLjA3bC0xNS41LTUzLjc5SDM5NC45MWwtMjIuNzksNTMuNzlIMzI3LjQ1Wm03Mi45NCw3Mi40OGE0LjEyLDQuMTIsMCwwLDAsNC4xLTNsMTEuNC0yNi44OXExLjM3LTMtMS41OS0zSDQyNWwtMTMuOSwzMi44MloiLz4NCiAgICA8cGF0aCBjbGFzcz0iY2xzLTEiIGQ9Ik01NzUuMjEsMTc4LjhINjg3LjM1cTExLjYzLDAsMTguMTIsNi4zOHQ2LjUsMTYuNjRhMzUuNzIsMzUuNzIsMCwwLDEtMy4xOSwxNC4zNmwtMTgsNDIuNEE2OS4yMSw2OS4yMSwwLDAsMSw2NzAuOTQsMjg1UTY1Ny43MiwyOTYsNjQyLDI5Nkg1NzBsLTE5LjgzLDQ3SDUwNS40NlptNjguMTUsNzkuMzJjMS44MiwwLDMuMTktMSw0LjEtM2wxNC4zNi0zMy43M2EyLjYsMi42LDAsMCwwLC4yMy0xLjE0LDEuNjEsMS42MSwwLDAsMC0xLjgyLTEuODNINjAzbC0xNi44NywzOS42NloiLz4NCiAgICA8cGF0aCBjbGFzcz0iY2xzLTIiIGQ9Ik03NDAuOTEsMTc4LjhoMzcuODRsOS44LDk1LjczLDg3LjA3LTk1LjczSDkxOEw4NDguMjcsMzQyLjkxSDgwMy42bDI3LjgtNjUuNDEtNDYuNzIsNDcuNjRoLTM1LjFsLTYuMTYtNDcuNDItMjcuNTgsNjUuMTlINjcxLjE3WiIvPg0KICAgIDxwYXRoIGNsYXNzPSJjbHMtMiIgZD0iTTEwMzAuMTYsMzAzLjI1bC0xNi44NywzOS42Nkg4NzYuNTNMOTQ2LjI4LDE3OC44SDEwODNsLTE2Ljg3LDM5LjY2SDk3NC4wOWwtMTAuOTQsMjUuNzZIMTA0NWwtMTQuMTMsMzMuMjhIOTQ5bC0xMC45NCwyNS43NVoiLz4NCiAgICA8cGF0aCBjbGFzcz0iY2xzLTIiIGQ9Ik0xMTU3LjEyLDMwMy4yNWEyLjQ5LDIuNDksMCwwLDAsMi41LTEuODJsNy4zLTE3LjA5aDQ0LjY3TDExOTYuMDksMzIxYTM2LDM2LDAsMCwxLTEzLDE1LjVxLTkuMTIsNi4zOS0xOC4yMyw2LjM4aC05NXEtMTUuNzMsMC0yMi0xMC44MnQuNTctMjYuNTZsMzcuODQtODkuMzVhNzMuMTksNzMuMTksMCwwLDEsMTguNjktMjYuNTUsNDAuNDIsNDAuNDIsMCwwLDEsMjcuODEtMTAuODNoMTAxLjg4cTkuMTIsMCwxMi43Nyw2LjM4dC0uMjMsMTUuNWwtMTUuNSwzNi43SDExODdsNy4wNi0xNy4wOWMuNjEtMS4yMi4zMS0xLjgzLS45MS0xLjgzSDExMzNhNC41NCw0LjU0LDAsMCwwLTQuMzQsM2wtMzMuNSw3OC44NmMtLjc2LDItLjE1LDMsMS44MiwzWiIvPg0KICAgIDxwYXRoIGNsYXNzPSJjbHMtMiIgZD0iTTEwMS4wOSwxODQuMjJjLjgxLTg0Ljk0LDExMS43NS0xMTQuMDYsMTU0LjY3LTQyLjMyQzI4MS44NCwxMjguNCwzMzguMzEsMTAwLDMzOC4zMSwxMDBhMTUuNzQsMTUuNzQsMCwwLDAsMC0yMi4yNUwyOTAuNjUsMzAuMTNhMTUuNzEsMTUuNzEsMCwwLDAtMjIuMjQsMGwtMTguNiwxOC42QTE0OC43LDE0OC43LDAsMCwwLDIzMy42NSw0MlYxNS43M0ExNS43MywxNS43MywwLDAsMCwyMTcuOTIsMGgtNjcuNGExNS43MywxNS43MywwLDAsMC0xNS43MywxNS43M1Y0MmExNDcuODcsMTQ3Ljg3LDAsMCwwLTE2LjE2LDYuNzFMMTAwLDMwLjEzYTE1LjczLDE1LjczLDAsMCwwLTIyLjI1LDBMMzAuMTMsNzcuNzhhMTUuNzMsMTUuNzMsMCwwLDAsMCwyMi4yNWwxOC42LDE4LjZBMTQ4LjcsMTQ4LjcsMCwwLDAsNDIsMTM0Ljc5SDE1LjczQTE1LjczLDE1LjczLDAsMCwwLDAsMTUwLjUydjY3LjRhMTUuNzMsMTUuNzMsMCwwLDAsMTUuNzMsMTUuNzNINDJhMTQ5LjUzLDE0OS41MywwLDAsMCw2LjcxLDE2LjE2TDMwLjEyLDI2OC40YTE1Ljc0LDE1Ljc0LDAsMCwwLDAsMjIuMjVsNDcuNjYsNDcuNjZhMTUuNzMsMTUuNzMsMCwwLDAsMjIuMjQsMGwzLjMxLTMuMzFTMTI4LDI4OC4zMSwxNDEuOSwyNTUuNzZhODMuMDcsODMuMDcsMCwwLDEtNDAuODEtNzEuNTRabTAsMCIvPg0KPC9zdmc+"));
            var DivTitulo = Header.Append("div", "rpt-nome");
            DivTitulo.Append("h1").InserirTexto("Relatório de Processos Cadastrados");
            DivTitulo.Append("p").InserirTexto(QuantProcs);

            return Header;
        }

        private void CriarGrid(WebControl TBody)
        {
            foreach (ProcessoDeListagem Proc in this.Processos)
            {
                var TR = TBody.Append("tr");

                TR.Append("td", "nw").InserirTexto(Proc.Numero);
                TR.Append("td", "nw").InserirTexto(Proc.Partes[0].Nome);
                TR.Append("td", "nw").InserirTexto(Proc.Comarca);


                TR.Append("td", "c nw").InserirTexto(PrintObjetoNomeIndex(_ObjetoFactory.ObterObjeto(TiposObjetosJuridicos.NATUREZA_JURIDICA, Proc.RefIDs.NaturezaID)));
                TR.Append("td", "r nw").InserirTexto(Proc.ValorDaCausa.ToString("c2"));
                TR.Append("td", "c nw").InserirTexto(PrintObjetoNomeIndex(_ObjetoFactory.ObterObjeto(TiposObjetosJuridicos.UNIDADE, Proc.RefIDs.UnidadeID)));
                TR.Append("td", "c nw").InserirTexto(PrintObjetoNomeIndex(_ObjetoFactory.ObterObjeto(TiposObjetosJuridicos.PROBABILIDADE, Proc.RefIDs.ProbabilidadeID)));
                TR.Append("td", "c nw").InserirTexto(PrintObjetoNomeIndex(_ObjetoFactory.ObterObjeto(TiposObjetosJuridicos.RESULTADO_PROCESSUAL, Proc.RefIDs.ResultadoProcessualID)));
            }
        }

        private string PrintObjetoNomeIndex(IReadOnlyObjetoNomeIndex Objeto)
        {
            return (Objeto is null) ? "-" : Objeto.Nome;
        }

        private WebControl CriarHeader()
        {
            var Header = new WebControl("head");
            Header.Append("meta", null, new TagAttribute("chartset", "UTF-8"));
            Header.Append("meta", null, new[] { new TagAttribute("name", "viewport"), new TagAttribute("content", "idth=device-width, initial-scale=1.0") });
            Header.Append("title").InserirTexto("Relatório de Processos");
            Header.Controls.Add(CriarCss());

            return Header;
        }

        private WebControl CriarCss()
        {
            var Style = new WebControl("style").InserirTexto(@"
                    body{
                      font-family: sans-serif;
                      font-size: 10px;
                    }
                    header{
                      display: flex;
                       justify-content: space-between;
                    }
                    .rpt-nome h1{
                      font-size: 16px;
                    }
                    .rpt-nome p{
                      text-align: right;
                      padding: 0;
                      margin: 0;
                    }
                    img{
                      width: 150px;
                      margin: 10px;
                      margin-bottom: 20px;
                    }
                    table{
                      border-collapse: collapse;
                      width: 100%;
                    }
                    th{
                      background-color: #ccc;
                      padding: 5px 0;
                    }
                    td{
                      border-bottom: 1px solid black;
                      padding: 3px 10px;
                    }
                    td.c{
                      text-align: center;
                    }
                    td.r{
                      text-align: right;
                    }
                    td.nw{
                       text-wrap: nowrap;
                    }
                    td:first-child{
                        min-width: 130px;
                    }
                    th.wvc{
                        min-width: 100px;
                    }
                    ");


            return Style;
        }

        private WebControl CriarHtml()
        {
            return new WebControl("html", null, new TagAttribute("lang", "pt-br"));
        }
    }
}
