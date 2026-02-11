using Pnukee.Framework.Net.Data.BD;

namespace Pnukee.ERP.Core.BackEnd.Dados
{
    public interface IBDConectorProvider
    {

        public BDConector ObterBDConector();

    }
}
