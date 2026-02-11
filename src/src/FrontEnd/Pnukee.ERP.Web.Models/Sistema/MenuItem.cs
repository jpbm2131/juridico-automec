using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.Models.Sistema
{
    public class MenuItem : Objeto, ICloneable
    {
        private bool _Visivel = true;
        private string[] _Permissoes;
        private Guid _PrivID = Guid.NewGuid();

        public Guid ID { get; set; }
        public string Caption { get; set; }
        public string Icone { get; set; }
        public string Link { get; set; }
        public bool InicioDeGrupo { get; set; }

        public string[] Permissoes
        {
            get => _Permissoes;
            set
            {
                if (value.SafeCount() == 0)
                {
                    _Permissoes = null;
                    return;
                }
                var PermissoesItems = value.ToList();
                PermissoesItems.RemoveAll(x => x is null || x.IsNullOrEmpty());
                if (PermissoesItems.Count == 0)
                {
                    _Permissoes = null;
                    return;
                }

                _Permissoes = PermissoesItems.ToArray();
            }
        }

        public MenuItem[] SubMenus { get; set; }
        public bool Valido => this.Validate();
        public bool Root => this.Parent is null;
        public bool Leaf => this.SubMenus.SafeCount() == 0;
        public bool Visivel
        {
            get => _Visivel && Valido;
            set => _Visivel = value;
        }

        private bool Validate()
        {

            var Ret = !Caption.IsNullOrEmpty();

            Ret = Ret && (this.SubMenus.SafeCount() > 0 || !this.Link.IsNullOrEmpty());
            if (Ret && this.SubMenus.SafeCount() > 0)
            {
                Ret = this.SubMenus.Any(x => x.Visivel);
            }
            return Ret;

        }

        #region Overrides of Objeto

        protected override string GetToString()
        {
            return this.Caption ?? "Menu Sem Caption";
        }

        #endregion

        public bool TentarMesclar(MenuItem Menu)
        {
            if (this.ID.Equals(Menu.ID)) return true;
            if (!this.Semelhante(Menu))
            {
                return false;
            }

            if (!this.Valido || !Menu.Valido)
            {
                return false;
            }

            this.Assign(Menu);
            this.AppendSubMenus(Menu);

            return true;
        }

        private void AppendSubMenus(MenuItem Menu)
        {

            if (Menu.SubMenus.SafeCount() == 0) return;
            if (this.SubMenus.SafeCount() == 0)
            {
                this.SubMenus = Menu.SubMenus;
                return;
            }

            var MeusSubMenus = new List<MenuItem>();
            var NovosSubMenus = new List<MenuItem>();
            foreach (var MySubMenu in this.SubMenus)
            {
                foreach (var SubMenu in Menu.SubMenus)
                {
                    if (!MySubMenu.TentarMesclar(SubMenu))
                    {

                        if (!NovosSubMenus.Any(x => x.Semelhante(SubMenu)))
                        {
                            NovosSubMenus.Add(SubMenu);

                        }

                    }

                    MeusSubMenus.Add(MySubMenu);
                }

            }

            NovosSubMenus.RemoveAll(x => !x.Visivel || MeusSubMenus.Any(x.Semelhante));

            if (NovosSubMenus.Count > 0)
            {

                MeusSubMenus.AddRange(NovosSubMenus);
            }

            this.SubMenus = MeusSubMenus.ToArray();

        }

        private void Assign(MenuItem Menu)
        {
            if (Menu.Permissoes.SafeCount() > 0)
            {
                var P = this.Permissoes.ToList();
                P.AddRange(Menu.Permissoes);

                this.Permissoes = P.ToArray();

            }

            this.Icone = Menu.Icone;
            this.InicioDeGrupo = Menu.InicioDeGrupo;
            this.Link = Menu.Link;
            this.Visivel = Menu.Visivel;

        }

        public bool Semelhante(MenuItem Menu)
        {
            return this.Caption.Equals(Menu.Caption, StringComparison.OrdinalIgnoreCase);
        }

        private void SetParent(MenuItem Parent)
        {
            this.Parent = Parent;
            SetarParentsNosSubMenus();

        }

        public MenuItem Parent { get; private set; }

        public void SetarParentsNosSubMenus()
        {
            if (this.SubMenus.SafeCount() == 0) return;

            foreach (var SubMenu in SubMenus)
            {
                SubMenu.SetParent(this);
            }
        }

        #region Implementation of ICloneable

        public object Clone()
        {
            var Ret = (MenuItem)this.MemberwiseClone();
            if (Ret.SubMenus.SafeCount() > 0)
            {
                Ret.SubMenus = Ret.SubMenus.Select(x => (MenuItem)x.Clone()).ToArray();
            }

            return Ret;
        }

        #endregion
    }
}
