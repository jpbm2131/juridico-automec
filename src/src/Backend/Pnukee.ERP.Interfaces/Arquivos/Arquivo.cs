namespace Pnukee.ERP.Interfaces.BackEnd.Arquivos
{
    public class Arquivo
    {

        public string OriginalFileName { get; set; }
        public string CloudFilename { get; set; }
        public byte[] Dados { get; set; }
        public string MetaData { get; set; }
        public int ClienteID { get; set; }
        public int RegistroID { get; set; }
    }
}
