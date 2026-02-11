using System.Collections;
using RabbitMQ.Client;

namespace Pnukee.ERP.Notificacoes
{
    public class NotificacoesManager : IReadOnlyList<INotificacao>
    {

        private readonly List<INotificacao> _Buffer = new();

        public NotificacoesManager(IConnection Rabbit)
        {



        }

        #region Implementation of IEnumerable

        public IEnumerator<INotificacao> GetEnumerator()
        {
            return _Buffer.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion

        #region Implementation of IReadOnlyCollection<out INotificacao>

        public int Count => _Buffer.Count;

        #endregion

        #region Implementation of IReadOnlyList<out INotificacao>

        public INotificacao this[int index] => _Buffer[index];

        #endregion


        public NotificacoesManager AdicionarNotificacao(INotificacao Notificacao)
        {
            if (Notificacao == null) throw new ArgumentNullException(nameof(Notificacao));
            _Buffer.Add(Notificacao);
            return this;
        }

        public void EnviarNotificacoes()
        {
            _Buffer.Clear();
        }

    }
}
