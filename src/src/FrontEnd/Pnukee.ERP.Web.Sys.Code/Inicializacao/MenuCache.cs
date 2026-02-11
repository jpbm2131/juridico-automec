using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.ERP.Core.Converters;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.ERP.Web.Configs;
using Pnukee.ERP.Web.Models.Sistema;

namespace Pnukee.ERP.Web.Sys.Code.Inicializacao
{
    public class MenuCache : IMenuCache
    {

        private MenuItem[] _MenuItens;


        private MenuItem[] MesclarJsonMenus(string[] Menus)
        {

            var JsonMenuTrees = SplitMenus(Menus);
            var MenuTrees = ConverterMenuTree(JsonMenuTrees);

            var RootGroups = MenuTrees.GroupBy(x => x.Caption.ToLowerInvariant());

            var RootMenus = new List<MenuItem>();

            foreach (var RootGroup in RootGroups)
            {

                var CurItem = RootGroup.First();
                var IsFirst = true;

                foreach (var Root in RootGroup)
                {
                    if (IsFirst)
                    {
                        IsFirst = false;
                        continue;
                    }

                    CurItem.TentarMesclar(Root);

                }

                RootMenus.Add(CurItem);
            }

            return RootMenus.ToArray();

        }

        private MenuItem[] ConverterMenuTree(JToken[] MenuTrees)
        {
            var JSerializer = new JsonSerializer();
            JSerializer.Converters.Add(new StringArrayJsonConverter());
            JSerializer.NullValueHandling = NullValueHandling.Ignore;


            var Ret = new List<MenuItem>();

            foreach (var MenuTree in MenuTrees)
            {
                var Root = MenuTree.ToObject<MenuItem>(JSerializer);
                Ret.Add(Root);
            }

            return Ret.ToArray();
        }




        private JToken[] SplitMenus(string[] Menus)
        {

            var TKMenus = new List<JToken>();

            foreach (var MenuGrupo in Menus)
            {
                var JTK = JToken.Parse(MenuGrupo);

                if (JTK.Type == JTokenType.Array)
                {
                    foreach (var TkItem in JTK)
                    {
                        TKMenus.Add(TkItem);
                    }

                } else
                {
                    TKMenus.Add(JTK);
                }


            }

            return TKMenus.ToArray();
        }




        private string[] CarregarJsonsDeMenus()
        {

            var type = typeof(IMenuSource);

            var Assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var types = Assemblies.SelectMany(s => s.GetTypes());

            var Sources = types.Where(p => !p.IsInterface && p.IsAssignableTo(type));

            var Ret = new List<string>();

            foreach (var t in Sources)
            {
                var Source = Activator.CreateInstance(t);
                Ret.AddRange(((IMenuSource)Source).ObterJsonMenu());
            }

            return Ret.ToArray();

        }

        #region Implementation of IMenuCache

        public MenuItem[] ObterMenus()
        {

            if (_MenuItens is null)
            {
                var Menus = CarregarJsonsDeMenus();
                _MenuItens = MesclarJsonMenus(Menus);
                _MenuItens = RemoverInvisiveis(_MenuItens);
                _MenuItens.ForIn(x => x.SetarParentsNosSubMenus());
            }

            return _MenuItens.Select(x => (MenuItem)x.Clone()).ToArray();

        }



        private MenuItem[] RemoverInvisiveis(MenuItem[] MenuItens)
        {
            if (MenuItens is null) return null;

            var ColRet = new List<MenuItem>();
            foreach (var MenuItem in MenuItens)
            {
                MenuItem.SubMenus = RemoverInvisiveis(MenuItem.SubMenus);

                if (MenuItem.Visivel)
                {
                    ColRet.Add(MenuItem);
                }
            }

            return ColRet.ToArray();

        }

        #endregion


    }


}