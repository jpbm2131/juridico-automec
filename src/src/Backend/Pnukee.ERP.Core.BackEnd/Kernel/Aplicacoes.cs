using Pnukee.ERP.Globals.Kernel;
using Pnukee.ERP.Interfaces.Kernel;

namespace Pnukee.ERP.Core.BackEnd.Kernel
{

    public class Aplicacoes : IAplicacoes
    {
        private readonly ISistema _Sistema;
        private Type[] _APPTipos;

        private readonly Dictionary<string, IModuloAPP> _DicInstances = new();

        public Aplicacoes(ISistema Sistema)
        {
            _Sistema = Sistema;
        }


        #region Implementation of IAplicacoes

        public T ObterAplicacao<T>() where T : IModuloAPP
        {
            var APPTypeName = typeof(T).FullName!;

            if (_DicInstances.ContainsKey(APPTypeName))
            {
                if (_DicInstances.TryGetValue(APPTypeName, out var Instance))
                {
                    return (T)Instance;
                };
            }

            var Tipo = _APPTipos.FirstOrDefault(x => x.IsAssignableTo(typeof(T)));
            if (Tipo is null) return default;


            var Ret = (T)Activator.CreateInstance(Tipo, _Sistema);

            _DicInstances.Add(typeof(T).FullName!, Ret);

            return Ret;

        }

        #endregion

        public void Registrar(Type[] TiposDeAplicacoes)
        {
            _APPTipos = TiposDeAplicacoes;
        }
    }
}
