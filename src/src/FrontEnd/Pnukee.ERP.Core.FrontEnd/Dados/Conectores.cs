using Pnukee.ERP.Interfaces.Kernel;
using StackExchange.Redis.Extensions.Core.Abstractions;

namespace Pnukee.ERP.Core.FrontEnd.Dados
{


    public class Conectores : IConectores
    {
        private readonly ConexoesInfoBase _ConexoesInfo;

        public Conectores(ConexoesInfoBase ConexoesInfo)
        {
            _ConexoesInfo = ConexoesInfo;
        }


        public IRedisDatabase Redis => _ConexoesInfo.ObterConexaoRedis();


    }
}