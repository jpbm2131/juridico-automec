function SetSelect2AutoOpen() {

    // on first focus (bubbles up to document), open the menu
    $(document).on('focus',
        '.select2-selection.select2-selection--single',
        function (e) {
            window.$(this).closest('.select2-container').siblings('select:enabled').select2('open');
            const Item = window.$('.select2-search__field').get(0);
            if (Item) {
                Item.focus();
            }
        });

    // steal focus during close - only capture once and stop propogation
    $('select.select2').on('select2:closing',
        function (e) {
            window.$(e.target).data('select2').$selection.one('focus focusin',
                function (e) {
                    e.stopPropagation();
                });
        });

}
function SpySideBar(JSCore, $) {

    function SetMenu() {

        const WinScreen = {
            Altura: window.outerHeight,
            Largura: window.outerWidth
        };

        $('.js-main-sidebar').toggleClass('sidebar-main-resized', (WinScreen.Largura <= 1366));

        const Sz = window.sessionStorage.getItem('szAlert');

        if (WinScreen.Largura < 1366 && !Sz) {
            window.sessionStorage.setItem('szAlert', true);
            JSCore.Popup.Toast.Alerta(
                'A resolucão mínima do sistema é de 1366x768px.<br>Resoluções abaixo da especificada pode trazer problemas de usabilidade.',
                'Baixa Resolução',
                { timeout: 0, class: 'js-resize-popup' });
        } else {
            if (Sz) {
                const $Popup = $('.js-resize-popup');
                if ($Popup.length > 0) {
                    window.sessionStorage.removeItem('szAlert');
                    $Popup.closest('.iziToast-wrapper').remove();
                }
            }
        }
    }

    window.addEventListener('resize', SetMenu);
    SetMenu();

}

window.PlaySound = (Seletor) => {

    const Som = window.$(Seletor).get(0).play();

    if (Som) {
        Som.then(_ => {
        }).catch(error => {
        });
    }

}
(function () {

    const SentryDebug = window.DebugMode;
    const Integracoes = [];



    if (!SentryDebug) {

        Integracoes.push(
            new window.Sentry.Integrations.Replay({
                maskAllText: false,
                blockAllMedia: true
            })
        );

        Integracoes.push(
            new window.Sentry.BrowserTracing({
                tracePropagationTargets: ['sys.pnkerp.local', /^\//]
            })
        );

    }


    window.Sentry.init({
        dsn: "https://87949b0c0e21460ea3e9921c6b790fc4@o1133989.ingest.sentry.io/4504726749052928",
        replaysSessionSampleRate: 0,
        replaysOnErrorSampleRate: 1,
        tracesSampleRate: 0.1,
        environment: ((SentryDebug) ? 'Debug' : 'Produçao'),
        release: '1.0',
        integrations: Integracoes,
        //beforeBreadcrumb(breadcrumb, hint) {
        //    //console.log(breadcrumb, hint);
        //    //return breadcrumb.category === "ui.click" ? null : breadcrumb;
        //}
        enabled: !JSCore.IsDebugMode
    });


})();


window.JSCore.Pronto((JSCore, $) => {


    function SetSentry() {

        if (window.FrontConfigs.Sessao) {
            const Sessao = window.FrontConfigs.Sessao;
            window.Sentry.setUser({ Cliente: Sessao.Cliente, Operador: Sessao.Operador });
            //window.Sentry.setTag('Cliente.ID', Sessao.Cliente.RegistroID);
            //window.Sentry.setTag('Cliente.Nome', Sessao.Cliente.Nome);
            //window.Sentry.setTag('Operador.Nome', Sessao.Operador.Nome);
            //window.Sentry.setTag('Operador.ID', Sessao.Operador.RegistroID);
        }


    }

    //Selec2
    $('select[readonly!="readonly"]').not('.js-no-select2').select2({
        language: 'pt-BR',
        theme: 'bootstrap',
        allowClear: true,
    });

    $('select[readonly="readonly"]').not('.js-no-select2').select2({
        language: 'pt-BR',
        theme: 'bootstrap',
        allowClear: true,
        disabled: 'readonly'
    });

    SetSelect2AutoOpen();

    //Switchery
    var elems = Array.prototype.slice.call(document.querySelectorAll('.js-switch'));
    elems.forEach(function (el) {
        el.switch = new Switchery(el, { size: 'small' });
    });

    //Ladda
    JSCore.Utils.LaddaBind();

    window.SignalRManager = new SignalRManagerControl(JSCore, $);
    window.ChatMonitor = new ChatMonitorControl(JSCore, $, SignalRManager);
    window.ActivityMonitor = new ActivityMonitorControl(JSCore, $, SignalRManager);
    window.MenuManager = new MenuManagerControl(JSCore, $);

    SpySideBar(JSCore, $);
    SetSentry();

});

