using Pnukee.ERP.ErpMec.Recall.Aplicacao;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.ErpMec.Recall.DTOs.Analises;

namespace Pnukee.ERP.ErpMec.Recall.AnalisadorDeLista
{
    internal class AnaliseDeListaBuilder
    {
        private readonly RecallService _Service;

        public AnaliseDeListaBuilder(RecallService Service)
        {
            _Service = Service;
        }


        public AnaliseDeLista AnalizarLista(ListaDeRecallAgregada Lista, AutorizacaoDeConvocacaoDeCidade[] CidadesSelecionadas)
        {

            var Analise = new AnaliseDeLista();
            Analise.AnaliseDeUF = GerarAnalisePorUF(Lista, CidadesSelecionadas);

            return Analise;

        }

        private AnaliseDeUF[] GerarAnalisePorUF(ListaDeRecallAgregada Lista, AutorizacaoDeConvocacaoDeCidade[] CidadesSelecionadas)
        {
            var UFGroups = Lista.Veiculos.GroupBy(x => x.UF).ToArray();
            var Analise = UFGroups
                .Select(x => new AnaliseDeUF(x.Key, this.BuildAnaliseDeCidades(x.ToArray(), Lista, CidadesSelecionadas)))
                .OrderByDescending(x => x.Quant)
                .ToArray();

            return Analise;
        }

        private AnaliseDeCidades[] BuildAnaliseDeCidades(Veiculo[] Veiculos, ListaDeRecallAgregada Lista, AutorizacaoDeConvocacaoDeCidade[] CidadesSelecionadas)
        {
            var Grp = Veiculos.GroupBy(x => x.ObterCidade());
            return Grp.Select(x => new AnaliseDeCidades(x.Key, x.ToArray(), Lista, CidadesSelecionadas)).ToArray();
        }


    }
}
