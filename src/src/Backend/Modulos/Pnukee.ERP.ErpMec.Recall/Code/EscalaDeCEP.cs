using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Locais;

namespace Pnukee.ERP.ErpMec.Recall.Code
{
    internal class EscalaDeCEP
    {
        private readonly List<UFCEPRange> _Escalas = new();
        public EscalaDeCEP()
        {

            _Escalas.Add(new UFCEPRange("AC", 69900000, 69999999));
            _Escalas.Add(new UFCEPRange("AL", 57000000, 57999999));
            _Escalas.Add(new UFCEPRange("AM", 69000000, 69299999));
            _Escalas.Add(new UFCEPRange("AM", 69400000, 69899999));
            _Escalas.Add(new UFCEPRange("AP", 68900000, 68999999));
            _Escalas.Add(new UFCEPRange("BA", 40000000, 48999999));
            _Escalas.Add(new UFCEPRange("CE", 60000000, 63999999));
            _Escalas.Add(new UFCEPRange("DF", 70000000, 72799999));
            _Escalas.Add(new UFCEPRange("DF", 73000000, 73699999));
            _Escalas.Add(new UFCEPRange("ES", 29000000, 29999999));
            _Escalas.Add(new UFCEPRange("GO", 72800000, 72999999));
            _Escalas.Add(new UFCEPRange("GO", 73700000, 76799999));
            _Escalas.Add(new UFCEPRange("MA", 65000000, 65999999));
            _Escalas.Add(new UFCEPRange("MG", 30000000, 39999999));
            _Escalas.Add(new UFCEPRange("MS", 79000000, 79999999));
            _Escalas.Add(new UFCEPRange("MT", 78000000, 78899999));
            _Escalas.Add(new UFCEPRange("PA", 66000000, 68899999));
            _Escalas.Add(new UFCEPRange("PB", 58000000, 58999999));
            _Escalas.Add(new UFCEPRange("PE", 50000000, 56999999));
            _Escalas.Add(new UFCEPRange("PR", 80000000, 87999999));
            _Escalas.Add(new UFCEPRange("RJ", 20000000, 28999999));
            _Escalas.Add(new UFCEPRange("RN", 59000000, 59999999));
            _Escalas.Add(new UFCEPRange("RO", 76800000, 76999999));
            _Escalas.Add(new UFCEPRange("RR", 69300000, 69399999));
            _Escalas.Add(new UFCEPRange("RS", 90000000, 99999999));
            _Escalas.Add(new UFCEPRange("SC", 88000000, 89999999));
            _Escalas.Add(new UFCEPRange("SE", 49000000, 49999999));
            _Escalas.Add(new UFCEPRange("SP", 01000000, 19999999));
            _Escalas.Add(new UFCEPRange("TO", 77000000, 77999999));


        }

        public bool ConfirmarEscala(string UF, string CEP)
        {
            if (UF.IsNullOrEmpty() || CEP.IsNullOrEmpty())
            {
                return false;
            }

            CEP = CEP.SomenteNumeros();
            if (CEP.IsNullOrEmpty())
            {
                return false;
            }

            var nCEP = Convert.ToInt32(CEP);

            var UFCep = _Escalas.FirstOrDefault(x => x.Min <= nCEP && x.Max >= nCEP);
            if (UFCep is null)
            {
                return false;
            }


            return UFCep.UF.Equals(UF, StringComparison.OrdinalIgnoreCase);


        }

        public UF ObterUFPelaFaixa(string CEP)
        {
            if (CEP.IsNullOrEmpty() || CEP.SomenteNumeros().IsNullOrEmpty())
            {
                return null;
            }
            var NCEP = Convert.ToInt32(CEP.SomenteNumeros());
            var UFItem = _Escalas.FirstOrDefault(x => x.Min <= NCEP && x.Max >= NCEP);

            if (UFItem is null) return null;

            return UFs.ObterUF(UFItem.UF);

        }
    }

    internal class UFCEPRange
    {
        public UFCEPRange(string UF, int Min, int Max)
        {
            this.Min = Min;
            this.Max = Max;
            this.UF = UF;
        }

        public int Min { get; }
        public int Max { get; }
        public string UF { get; }
    }
}
