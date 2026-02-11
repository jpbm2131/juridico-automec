const MenuManagerControl = function (JSCore, $, AutoInit = true) {

    const Me = {
        Init: () => {

            Me.BindEvents();
            Me.ProcessaCookie();
            Me.ProcessarHash();
        },
        BindEvents: () => {
        },
        ProcessarHash: () => {

            const Hash = window.location.hash;
            if (!Hash) {
                return;
            }

            if (!Hash.startsWith('#mn-')) return;

            const menuID = Hash.replace('#mn-', '#mn_');

            Me.ExpandirMenu(menuID);

        },
        ExpandirMenu: (MenuID) => {

            const $Menu = $(MenuID);
            if ($Menu.length === 0) return;

            Me.ExpandirParent($Menu);


        },
        ExpandirParent: ($Menu) => {

            $Menu.parents('ul').not('[data-nav-type="accordion"]').addClass('show');
            $Menu.parents('li').addClass('nav-item-open');
            $Menu.addClass('nav-item-open');
            $Menu.addClass('nav-item-selected');
        },
        ProcessaCookie: () => {

            const CookieVal = Me.ObterCookie();
            if (CookieVal) {
                Me.ExpandirMenu(`#mn_${CookieVal}`);
            }


        },
        ObterCookie: () => {
            const name = 'mnusel=';
            const decodedCookie = decodeURIComponent(document.cookie);
            const ca = decodedCookie.split(';');
            for (let i = 0; i < ca.length; i++) {
                let c = ca[i];
                while (c.charAt(0) === ' ') {
                    c = c.substring(1);
                }
                if (c.indexOf(name) === 0) {
                    return c.substring(name.length, c.length);
                }
            }
            return null;
        }
    };

    // Retorno de Objeto

    const _MenuManager = {
        Init: Me.Init
    };


    if (AutoInit) {
        Me.Init();
    }

    return _MenuManager;
}
