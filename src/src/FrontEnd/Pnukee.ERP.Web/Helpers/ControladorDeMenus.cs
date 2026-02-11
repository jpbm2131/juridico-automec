using Pnukee.ERP.Web.Models.Acesso;
using Pnukee.ERP.Web.Models.Sistema;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Helpers
{
    internal class ControladorDeMenus
    {
        private readonly Sessao _Sessao;
        private readonly MenuItem[] _Menus;
        private MenuItem[] _Sanitizado;

        public ControladorDeMenus(MenuItem[] Menus, Sessao Sessao)
        {
            _Menus = Menus;
            _Sessao = Sessao;

        }


        public MenuItem[] ObterMenus()
        {
            return _Sanitizado ??= this.Sanitizar();
        }

        private MenuItem[] Sanitizar()
        {
            var Ret = InvalidarPorPermissoes();
            return this.RemoverInvisiveis(Ret);
        }

        private MenuItem[] RemoverInvisiveis(MenuItem[] Menus)
        {
            if (Menus is null) return null;

            var ColRet = new List<MenuItem>();
            foreach (var MenuItem in Menus)
            {
                MenuItem.SubMenus = RemoverInvisiveis(MenuItem.SubMenus);

                if (MenuItem.Visivel)
                {
                    ColRet.Add(MenuItem);
                }
            }

            return ColRet.ToArray();
        }

        private MenuItem[] InvalidarPorPermissoes()
        {
            var Permissoes = _Sessao.Permissoes.ToList();
            var Proibicoes = _Sessao.Proibicoes;

            Permissoes.RemoveAll(x => Proibicoes.Any(y => y.Equals(x, StringComparison.OrdinalIgnoreCase)));

            return InvalidarMenus(_Menus, Permissoes.ToArray(), Proibicoes);

        }

        private MenuItem[] InvalidarMenus(MenuItem[] MenuItems, string[] Permissoes, string[] Proibicoes)
        {
            if (MenuItems is null) return null;

            var ColRet = new List<MenuItem>();

            foreach (var MenuItem in MenuItems)
            {
                if (MenuItem.Permissoes.SafeCount() == 0)
                {
                    MenuItem.SubMenus = InvalidarMenus(MenuItem.SubMenus, Permissoes, Proibicoes);
                    ColRet.Add(MenuItem);

                } else
                {

                    var Proibido = MenuItem.Permissoes.Any(x => Proibicoes.Any(y => x.Equals(y, StringComparison.OrdinalIgnoreCase)));
                    if (Proibido)
                    {
                        MenuItem.Visivel = false;
                        continue;
                    }

                    var Permitido = MenuItem.Permissoes.Any(x => Permissoes.Any(y => x.Equals(y, StringComparison.OrdinalIgnoreCase)));
                    if (Permitido)
                    {
                        MenuItem.SubMenus = InvalidarMenus(MenuItem.SubMenus, Permissoes, Proibicoes);
                        ColRet.Add(MenuItem);
                    }
                }
            }

            return ColRet.ToArray();
        }


    }
}
