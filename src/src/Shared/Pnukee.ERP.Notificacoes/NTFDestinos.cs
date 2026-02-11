using System.Collections;

namespace Pnukee.ERP.Notificacoes
{
    public sealed class NTFDestinos : IReadOnlyList<NTFDestino>
    {
        private readonly List<NTFDestino> _DestinosBuffer = new();
        #region Implementation of IEnumerable

        public IEnumerator<NTFDestino> GetEnumerator()
        {
            return _DestinosBuffer.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion

        #region Implementation of IReadOnlyCollection<out NTFDestino>

        public int Count => _DestinosBuffer.Count;

        #endregion

        #region Implementation of IReadOnlyList<out NTFDestino>

        public NTFDestino this[int index] => _DestinosBuffer[index];

        #endregion

        public NTFDestinos AddOperador(int OperadorID, int ClienteID)
        {
            _DestinosBuffer.Add(NTFDestino.Operador(OperadorID, ClienteID));
            return this;
        }
        public NTFDestinos AddOperadores(int[] OperadorIDs, int ClienteID)
        {
            _DestinosBuffer.AddRange(NTFDestino.Operadores(OperadorIDs, ClienteID));
            return this;
        }

        public NTFDestinos AddOperadores((int OperadorID, int ClienteID)[] Operadores)
        {
            _DestinosBuffer.AddRange(NTFDestino.Operadores(Operadores));
            return this;
        }

        public NTFDestinos AddCliente(int ClienteID)
        {
            _DestinosBuffer.Add(NTFDestino.Cliente(ClienteID));
            return this;
        }
        public NTFDestinos AddClientes(int[] ClienteIDs)
        {
            _DestinosBuffer.AddRange(NTFDestino.Clientes(ClienteIDs));
            return this;
        }
        public NTFDestinos AddClientAdmins(int ClienteID)
        {
            _DestinosBuffer.Add(NTFDestino.ClienteAdmins(ClienteID));
            return this;
        }
        public NTFDestinos AddClientesAdmins(int[] ClienteIDs)
        {
            _DestinosBuffer.AddRange(NTFDestino.ClientesAdmins(ClienteIDs));
            return this;
        }

        public NTFDestinos AddClienteGrupo(string Grupo, int ClienteID)
        {
            _DestinosBuffer.Add(NTFDestino.ClienteGrupo(Grupo, ClienteID));
            return this;
        }

        public NTFDestinos AddClientesGrupo(string Grupo, int[] ClienteIDs)
        {
            _DestinosBuffer.AddRange(NTFDestino.ClientesGrupo(Grupo, ClienteIDs));
            return this;
        }
        public NTFDestinos AddClientesGrupos((string Grupo, int ClienteID)[] Grupos)
        {
            _DestinosBuffer.AddRange(NTFDestino.ClientesGrupos(Grupos));
            return this;
        }

        public NTFDestinos AddGlobal()
        {
            _DestinosBuffer.Add(NTFDestino.Global());
            return this;
        }

        public NTFDestinos AddGerencial()
        {
            _DestinosBuffer.Add(NTFDestino.Gerencial());
            return this;
        }
    }
}
