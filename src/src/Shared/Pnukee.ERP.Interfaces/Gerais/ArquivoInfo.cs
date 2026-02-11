namespace Pnukee.ERP.Interfaces.Gerais
{
    public class ArquivoInfo : ObjetoNomeIndex, IObjetoDeCliente
    {
        #region Implementation of IObjetoDeCliente

        public int ClienteID { get; set; }

        #endregion

        public long Tamanho { get; set; }
        public string CloudFilename { get; set; }
        public DateTime Data { get; set; }
        public int OperadorID { get; set; }
        public string DownloadCode { get; set; }
    }
}
