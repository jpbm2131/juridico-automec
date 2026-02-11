using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Juridico.Data
{
    internal class CacheControl
    {
        private static readonly Dictionary<int, NaturezaJuridica[]> _NaturezasJuridicas = new();
        private static readonly Dictionary<int, Unidade[]> _Unidades = new();
        private static readonly Dictionary<int, Probabilidade[]> _Probabilidades = new();
        private static readonly Dictionary<int, ResultadoProcessual[]> _ResultadosProcessuais = new();
        private static readonly Dictionary<int, Status[]> _Status = new();
        private static readonly Dictionary<int, Tipo[]> _Tipos = new();

        public NaturezaJuridica ObterNaturezaJuridica(int RegistroID, Func<int, NaturezaJuridica[]> ObterNaturezasJuridicasDoCliente, Func<int, NaturezaJuridica> ObterNaturezaJuridicaDoBanco)
        {
            var _DataCol = _NaturezasJuridicas.FirstOrDefault(x => x.Value.Any(y => y.RegistroID.Equals(RegistroID))).Value;
            if (_DataCol is not null) return _DataCol.FirstOrDefault(x => x.RegistroID.Equals(RegistroID));

            var Ret = ObterNaturezaJuridicaDoBanco(RegistroID);
            if (Ret is null) return null;

            if (_NaturezasJuridicas != null && _NaturezasJuridicas.ContainsKey(Ret.ClienteID)) _NaturezasJuridicas.Remove(Ret.ClienteID);

            _NaturezasJuridicas.Add(Ret.ClienteID, ObterNaturezasJuridicasDoCliente(Ret.ClienteID));
            return Ret;
        }

        public Unidade ObterUnidade(int RegistroID, Func<int, Unidade[]> ObterUnidadesDoCliente, Func<int, Unidade> ObterUnidadeDoBanco)
        {
            var _DataCol = _Unidades.FirstOrDefault(x => x.Value.Any(y => y.RegistroID.Equals(RegistroID))).Value;
            if (_DataCol is not null) return _DataCol.FirstOrDefault(x => x.RegistroID.Equals(RegistroID));

            var Ret = ObterUnidadeDoBanco(RegistroID);
            if (Ret is null) return null;

            if (_Unidades != null && _Unidades.ContainsKey(Ret.ClienteID)) _Unidades.Remove(Ret.ClienteID);

            _Unidades.Add(Ret.ClienteID, ObterUnidadesDoCliente(Ret.ClienteID));
            return Ret;
        }

        public Probabilidade ObterProbabilidade(int RegistroID, Func<int, Probabilidade[]> ObterProbabilidadesDoCliente, Func<int, Probabilidade> ObterProbabilidadesDoBanco)
        {
            var _DataCol = _Probabilidades.FirstOrDefault(x => x.Value.Any(y => y.RegistroID.Equals(RegistroID))).Value;
            if (_DataCol is not null) return _DataCol.FirstOrDefault(x => x.RegistroID.Equals(RegistroID));

            var Ret = ObterProbabilidadesDoBanco(RegistroID);
            if (Ret is null) return null;

            if (_Probabilidades != null && _Unidades.ContainsKey(Ret.ClienteID)) _Unidades.Remove(Ret.ClienteID);

            _Probabilidades.Add(Ret.ClienteID, ObterProbabilidadesDoCliente(Ret.ClienteID));
            return Ret;
        }

        public ResultadoProcessual ObterResultadoProcessual(int RegistroID, Func<int, ResultadoProcessual[]> ObterResultadosProcessuaisDoCliente, Func<int, ResultadoProcessual> ObterResultadoProcessualDoBanco)
        {
            var _DataCol = _ResultadosProcessuais.FirstOrDefault(x => x.Value.Any(y => y.RegistroID.Equals(RegistroID))).Value;
            if (_DataCol is not null) return _DataCol.FirstOrDefault(x => x.RegistroID.Equals(RegistroID));

            var Ret = ObterResultadoProcessualDoBanco(RegistroID);
            if (Ret is null) return null;

            if (_ResultadosProcessuais != null && _ResultadosProcessuais.ContainsKey(Ret.ClienteID)) _ResultadosProcessuais.Remove(Ret.ClienteID);

            _ResultadosProcessuais.Add(Ret.ClienteID, ObterResultadosProcessuaisDoCliente(Ret.ClienteID));
            return Ret;
        }

        public Status ObterStatus(int RegistroID, Func<int, Status[]> ObterStatusDoCliente, Func<int, Status> ObterStatusDoBanco)
        {
            var _DataCol = _Status.FirstOrDefault(x => x.Value.Any(y => y.RegistroID.Equals(RegistroID))).Value;
            if (_DataCol is not null) return _DataCol.FirstOrDefault(x => x.RegistroID.Equals(RegistroID));

            var Ret = ObterStatusDoBanco(RegistroID);
            if (Ret is null) return null;

            if (_Status != null && _Status.ContainsKey(Ret.ClienteID)) _Status.Remove(Ret.ClienteID);

            _Status.Add(Ret.ClienteID, ObterStatusDoCliente(Ret.ClienteID));
            return Ret;
        }

        public Tipo ObterTipo(int RegistroID, Func<int, Tipo[]> ObterTiposDoCliente, Func<int, Tipo> ObterTipoDoBanco)
        {
            var _DataCol = _Tipos.FirstOrDefault(x => x.Value.Any(y => y.RegistroID.Equals(RegistroID))).Value;
            if (_DataCol is not null) return _DataCol.FirstOrDefault(x => x.RegistroID.Equals(RegistroID));

            var Ret = ObterTipoDoBanco(RegistroID);
            if (Ret is null) return null;

            if (_Tipos != null && _Tipos.ContainsKey(Ret.ClienteID)) _Tipos.Remove(Ret.ClienteID);

            _Tipos.Add(Ret.ClienteID, ObterTiposDoCliente(Ret.ClienteID));
            return Ret;
        }
    }
}
