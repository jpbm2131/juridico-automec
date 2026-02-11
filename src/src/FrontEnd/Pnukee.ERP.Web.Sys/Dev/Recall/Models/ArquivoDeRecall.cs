using System;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Models
{
    public class ArquivoDeRecall : IArquivoModel
    {
        #region Implementation of IReadOnlyObjetoIndexado

        public int RegistroID { get; set; }

        #endregion

        #region Implementation of IReadOnlyObjetoNomeIndex

        public string Nome { get; set; }

        #endregion

        #region Implementation of IArquivoModel

        public DateTime Data { get; set; }
        public ObjetoNomeIndex Operador { get; set; }
        public long Tamanho { get; set; }

        #endregion
    }
}
