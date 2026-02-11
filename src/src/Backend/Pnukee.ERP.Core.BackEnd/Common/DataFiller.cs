using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.Core.BackEnd.Common
{
    public abstract class DataFiller<T>
    {
        private readonly DataPackSource _DataPackSource;
        private T _CurrentInstance;

        protected DataFiller(DataPackSource DataPackSource)
        {
            _DataPackSource = DataPackSource;
        }

        protected DataFiller(DataPackSource DataPackSource, T Instancia) : this(DataPackSource)
        {
            _CurrentInstance = Instancia;
        }

        public DataPackSource ObterDataPackSource()
        {
            return _DataPackSource;
        }
        #region Implementation of IDataPackConsumer
        protected abstract void Popular(T o, DataPack Dados);

        #endregion

        public virtual DataFiller<T> Instanciar(Func<DataPack, T> Instanciamento)
        {
            _CurrentInstance = Instanciamento.Invoke(this.ObterDataPack());
            return this;
        }

        private DataPack ObterDataPack()
        {
            var Ret = new DataPackEstrator();
            _DataPackSource.TransferirDados(Ret);
            return Ret.Dados;
        }

        private class DataPackEstrator : IDataPackConsumer
        {
            #region Implementation of IDataPackConsumer

            public void ReceberDados(DataPack Dados)
            {
                this.Dados = Dados;
            }

            public DataPack Dados { get; private set; }

            #endregion
        }

        private T ObterInstancia(DataPack DataPack)
        {
            if (_CurrentInstance is not null) return _CurrentInstance;
            return Activator.CreateInstance<T>();
        }

        private class RealFiller : IDataPackConsumer
        {
            private readonly DataFiller<T> _Container;
            private T _CurInstance;

            public RealFiller(DataFiller<T> Container)
            {
                _Container = Container;
            }
            public void ReceberDados(DataPack Dados)
            {
                _CurInstance = _Container.ObterInstancia(Dados);
                if (_CurInstance is null) return;

                _Container.Popular(_CurInstance, Dados);
            }

            public T InstanciaPopulada => _CurInstance;
        }

        public T ObterObjetoPopulado()
        {
            var RFiller = new RealFiller(this);
            if (_DataPackSource.Vazio) return default;

            _DataPackSource.TransferirDados(RFiller);
            return RFiller.InstanciaPopulada;
        }

        public T[] ObterListaPopulada()
        {
            var RetCol = _DataPackSource.ObterListaCarregada((Dados) => new RealFiller(this));
            return RetCol.Select(x => x.InstanciaPopulada).ToArray();
        }
        public T[] ObterListaPopulada(Func<DataPack, T> Instanciador)
        {

            var RetCol = _DataPackSource.ObterListaCarregada((Dados) =>
            {
                var Instancia = Instanciador(Dados);
                if (Instancia is null) return null;
                this._CurrentInstance = Instancia;

                return new RealFiller(this);

            });
            return RetCol.Select(x => x.InstanciaPopulada).ToArray();
        }
    }
}
