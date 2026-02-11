using Pnukee.ERP.Core.BackEnd.Dados;
using Pnukee.ERP.Interfaces.BackEnd.Dados;
using Pnukee.ERP.Interfaces.Dados;
using Pnukee.Framework.Net.Data.BD;

namespace Pnukee.ERP.API.Inicializacao
{
    internal class ConexoesInfo :
        ConexoesInfoBase,
        IRabbitConfigsSource,
        IRedisConfigsSource,
        INode4JConfigsSource,
        IPostgresConfigsSource
    {
        private IRabbitConfigs _RabbitConfigs;
        private IRedisConfigs _RedisConfigs;
        private INode4JConfigs _Node4JConfigs;

        public ConexoesInfo(string APPNome) : base(APPNome)
        {
        }

        #region Implementation of IRabbitConfigsSource

        public IRabbitConfigs RabbitConfigs
        {
            get => _RabbitConfigs ??= new RabbitConfigs();
            set => _RabbitConfigs = value;
        }

        #endregion

        #region Implementation of IRedisConfigsSource

        public IRedisConfigs RedisConfigs
        {
            get => _RedisConfigs ??= new RedisConfigs();
            set => _RedisConfigs = value;
        }

        #endregion

        #region Implementation of INode4JConfigsSource

        public INode4JConfigs Node4JConfigs
        {
            get => _Node4JConfigs ??= new Node4JConfigs();
            set => _Node4JConfigs = value;
        }


        #endregion


        #region Implementation of IBDInfoConfigsSource

        public BDInfo BDInfo { get; set; }

        #endregion

        #region Implementation of IPostgresConfigsSource

        public string PostgreeLicenceKey { get; set; }


        #endregion


    }
}
