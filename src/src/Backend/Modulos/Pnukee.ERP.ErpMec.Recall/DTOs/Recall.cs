using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.ErpMec.Recall.DTOs
{

    public class RecallIdent : ObjetoIndexado, IObjetoDeCliente
    {
        #region Implementation of IObjetoDeCliente
        public int ClienteID { get; set; }
        #endregion

        public string Codigo { get; set; }
        public string Motivo { get; set; }

    }


    public class Recall : RecallIdent
    {

        public string[] ArquivosCodes { get; set; }

        public DateTime DataInformativo { get; set; }

        public string Observacoes { get; set; }

        public string InstrucoesTecnicasHtml { get; set; }

        public DateTime DataCadastro { get; set; }
        public decimal Valor { get; set; }
        public decimal Bonus { get; set; }

        public string InstrucoesConvocacaoHtml { get; set; }

        public bool Ativo { get; set; }

    }

}