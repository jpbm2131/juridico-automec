using Pnukee.ERP.Core.FrontEnd.Dados;
using Pnukee.ERP.Interfaces.Dados;

namespace Pnukee.ERP.Web.Sys.Code.Inicializacao
{
    internal class ConexoesInfo :
        ConexoesInfoBase,
        IRedisConfigsSource
    {
        #region Implementation of IRedisConfigsSource

        public IRedisConfigs RedisConfigs { get; set; }

        #endregion
    }
}
