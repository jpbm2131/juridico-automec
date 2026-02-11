function TabsManagerControl(JSCore, $) {
    'use strict';

    let _OnTabChangingCallBack;
    let _OnTabChangedCallBack;
    let _OnTabHiddingCallBack;
    let _OnTabHiddeCallBack;

    let _Obj = {};

    const Me = {
        Init: () => {

            Me.BindEvents();

        },
        BindEvents: () => {

            $('a[data-toggle="tab"]').on('show.bs.tab', (e) => { Me.DispararEvento(e, 'tabchanging', _OnTabChangingCallBack, true, true); });
            $('a[data-toggle="tab"]').on('shown.bs.tab', (e) => { Me.DispararEvento(e, 'tabchanged', _OnTabChangingCallBack, false, true); });
        },
        TrocarTab: ($Tab) => {

            $Tab.tab('show');

        },
        DestruirTab: ($Tab) => {

            $Tab.tab('dispose');
            const $ContainerID = $($Tab.attr('href'));
            const $NavItem = $Tab.closest('.nav-item');

            $NavItem.remove();
            $ContainerID.remove();

        },
        OcultarTab($Tab) {

            const $ContainerID = $($Tab.attr('href'));
            const $NavItem = $Tab.closest('.nav-item');

            $NavItem.fadeOut();
        },
        ReexibirTab($Tab) {

            const $ContainerID = $($Tab.attr('href'));
            const $NavItem = $Tab.closest('.nav-item');

            $NavItem.fadeIn();
        },
        DesabilitarTab($Tab) {

            const $ContainerID = $($Tab.attr('href'));
            const $NavItem = $Tab.closest('.nav-item');

            $NavItem.addClass('disabled');
            $ContainerID.addClass('disabled');
        },
        HabilitarTab($Tab) {

            const $ContainerID = $($Tab.attr('href'));
            const $NavItem = $Tab.closest('.nav-item');

            $NavItem.removeClass('disabled');
            $ContainerID.removeClass('disabled');
        },
        DispararEvento: (e, evento, callBack, FluxoControlado, EhShowEvent) => {

            const Parent = $(e.target).closest('.nav-tabs').get(0);

            if (typeof callBack === 'function') {
                if (!callBack(e.currentTab, e.previousTab, Parent) && FluxoControlado) {
                    e.preventDefault();
                };
            }

            const event = jQuery.Event(evento);

            event.tabContainer = Parent;
            event.tabOcultando = e.relatedTarget;
            event.tabExibindo = e.target;

            $(_Obj).trigger(event);

        }
    }

    _Obj = {
        TrocarTab: Me.TrocarTab,
        DestruirTab: Me.DestruirTab,
        OcultarTab: Me.OcultarTab,
        ReexibirTab: Me.ReexibirTab,
        DesabilitarTab: Me.DesabilitarTab,
        HabilitarTab: Me.HabilitarTab
    }


    Object.defineProperties(_Obj,
        {
            //Este evento de CallBack deverá retornar True,
            //Caso contrário a operação será descartada
            'OnTabChangingCallBack': { //<- Ocorre antes da troca da tab
                get: () => {
                    return _OnTabChangingCallBack;
                },
                set: (value) => {
                    _OnTabChangingCallBack = value;
                }
            },
            'OnTabChangedCallBack': { //<- Ocorre quando a troca da tab foi concluída
                get: () => {
                    return _OnTabChangedCallBack;
                },
                set: (value) => {
                    _OnTabChangedCallBack = value;
                }
            }

        });

    Me.Init();
    return _Obj;

}