using Pnukee.ERP.Core.BackEnd.Configs;

namespace Pnukee.ERP.Core.BackEnd.Sistema.Configs
{
    public class GeraisConfigs : ConfigsBase
    {

        public GeraisConfigs(Configuracoes Configs) : base(Configs)
        {
        }

        private int _TempoDeSessaoEmMinutos = 9 * 60;
        private int _TokenExpiracaoEmMinutos = 9 * 60;
        private decimal _ValorDePesquisa = 5;


        public int TempoDeSessaoEmMinutos
        {
            get => _TempoDeSessaoEmMinutos;
            set
            {
                _TempoDeSessaoEmMinutos = value;
                base.Store();
            }
        }

        public int TokenExpiracaoEmMinutos
        {
            get => _TokenExpiracaoEmMinutos;
            set
            {
                _TokenExpiracaoEmMinutos = value;
                base.Store();
            }
        }

        public decimal ValorDePesquisa
        {
            get => _ValorDePesquisa;
            set
            {
                _ValorDePesquisa = value;
                base.Store();
            }
        }
    }
}
