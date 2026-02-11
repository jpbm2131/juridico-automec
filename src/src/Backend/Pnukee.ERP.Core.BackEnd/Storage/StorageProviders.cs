using System.Collections;

namespace Pnukee.ERP.Core.BackEnd.Storage
{
    public class StorageProviders : IReadOnlyList<StorageProvider>
    {
        private List<StorageProvider> _Buffer = new();

        #region Implementation of IEnumerable

        public IEnumerator<StorageProvider> GetEnumerator()
        {
            return _Buffer.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion

        #region Implementation of IReadOnlyCollection<out IStorageProvider>

        public int Count => _Buffer.Count;

        #endregion

        #region Implementation of IReadOnlyList<out IStorageProvider>

        public StorageProvider this[int index] => _Buffer[index];

        #endregion


        public void Adicionar(StorageProvider StorageProvider)
        {
            if (StorageProvider == null) throw new ArgumentNullException(nameof(StorageProvider));
            _Buffer.Add(StorageProvider);
        }

    }
}
