namespace Pnukee.ERP.Interfaces.BackEnd.Gerais
{
    public class APIResultInfo
    {
        public APIResultInfo(string Key, PesquisaAPIKeyTipos KeyTipo)
        {
            this.Key = Key;
            this.KeyTipo = KeyTipo;
        }
        public object Consulta { get; set; }
        public object Saldo { get; set; }
        public string Key { get; set; }
        public PesquisaAPIKeyTipos KeyTipo { get; set; }
    }
}
