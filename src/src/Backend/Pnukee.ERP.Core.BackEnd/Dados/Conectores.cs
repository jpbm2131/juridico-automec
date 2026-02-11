using Pnukee.ERP.Core.BackEnd.Sistema;
using Pnukee.ERP.Interfaces.BackEnd.Dados;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net.Data.BD;
using Pnukee.Framework.Net.Data.BD.PostgreSQL;
using RabbitMQ.Client;
using Serilog;
using StackExchange.Redis.Extensions.Core.Abstractions;

namespace Pnukee.ERP.Core.BackEnd.Dados
{


    public class Conectores : IConectores
    {
        private readonly ConexoesInfoBase _ConexoesInfo;
        private readonly ILogger _Log;
        private BDConector _BDConector;

        public Conectores(ConexoesInfoBase ConexoesInfo, ILogger Log)
        {
            _ConexoesInfo = ConexoesInfo;
            _Log = Log;
        }

        public BDConector BDConector
        {
            get
            {
                var BDInfoSrc = _ConexoesInfo as IBDInfoConfigsSource;
                if (BDInfoSrc is null) return null;

                BDLogAdapter BDLogger = null;

                if (_Log is not null)
                {
                    BDLogger = new BDLogAdapter(_Log);
                }
                if (_BDConector is null && BDInfoSrc.BDInfo is not null && BDInfoSrc.BDInfo.Valido)
                {
                    _BDConector = new BDConector(BDInfoSrc.BDInfo, new PostgreSQLBDEngine(LicenceKey: ((IPostgresConfigsSource)BDInfoSrc).PostgreeLicenceKey), false, BDLogger);
                }

                return _BDConector;

            }
        }

        public IRedisDatabase Redis => _ConexoesInfo.ObterConexaoRedis();
        public IConnection Rabbit => _ConexoesInfo.ObterConexaoRabbit();

    }


}