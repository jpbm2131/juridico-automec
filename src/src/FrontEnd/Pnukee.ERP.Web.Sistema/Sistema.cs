using Pnukee.ERP.Core.FrontEnd.Dados;
using Pnukee.ERP.Core.Kernel;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.ERP.Web.Sistema.Rest;

namespace Pnukee.ERP.Web.Sistema
{
    public class Sistema : Sistema<Configs>
    {
        private readonly Configs _Configs;
        private Services.Services _Services;
        private RestService _RestService;

        public Sistema(string APPNome, LoggerManager LoggerManager, ConexoesInfoBase ConexoesInfo, Configs Configs) : base(APPNome, LoggerManager)
        {
            _Configs = Configs;
        }
        public Services.Services Services => _Services ??= new Services.Services(this);

        #region Implementation of ISistema

        protected override Configs ObterConfigs()
        {
            return _Configs;
        }

        #endregion

        public RestService Rest => _RestService ??= new RestService(
            this.Configs.APIPublicaUrlBase,
            this.Configs.APIPrivadaUrlBase,
            this.Configs.PrivateToken,
            this.Configs.MockAPIPublicaUrlBase,
            this.Configs.MockPrivPublicaUrlBase,
            this.IniciarLogger("RestService"));

        public PermissaoInfo[] ObterPermissoesDoSistema()
        {
            var Assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var types = Assemblies.SelectMany(s => s.GetTypes());

            var Sources = types.Where(p => !p.IsInterface && p.IsAssignableTo(typeof(IPermissaoSource)));

            var Ret = new List<PermissaoInfo>();

            foreach (var t in Sources)
            {
                var Source = Activator.CreateInstance(t) as IPermissaoSource;
                Ret.AddRange(Source.ObterListaDePermissoes());
            }

            return Ret.ToArray();

        }

    }
}