const ActivityMonitorControl = function (JSCore, $, SignalRMgr, AutoInit = true) {

    const $IconContainer = $('#ActivityMonitorIcon');

    const Me = {
        Init: () => {

            Me.BindEvents();

            // ReSharper disable once VariableUsedInInnerScopeBeforeDeclared
            SignalRMgr.RegistrarClienteObserver(_ActivityMonitor);

        },
        BindEvents: () => { },
        IncrementarBullet: () => {

            let $CurrBullet = $('.js-actmonitor-badge', $IconContainer);

            if ($CurrBullet.length === 0) {
                $CurrBullet = $(window.Templates.ObterChatBullet(0));
                $('.js-act-mon-icon', $IconContainer).append($CurrBullet);
            }

            $CurrBullet.text(parseInt($CurrBullet.text()) + 1);
            window.PlaySound('#SoundNewAct');
        },
        OnSignalRStateChanged: (State, Erro) => {

            switch (State) {
                case SignalRMgr.States.Conectado:
                    console.log('Active Monitor -> Conectado');
                    Me.OnConectado();
                    break;
                case SignalRMgr.States.Erro:
                    console.error('Active Monitor -> Não Conectado', Erro);
                    break;
                case SignalRMgr.States.Reconectando:
                    console.warn('Active Monitor -> Reconectando', Erro);
                    break;
            }


        },

        OnConectado: () => {
            SignalRMgr.On('OnNovaAtividade', Me.OnNovaAtividade);
        },
        OnNovaAtividade: (data) => {
            console.log(data);
        }
    };

    // Retorno de Objeto

    const _ActivityMonitor = {
        Init: Me.Init,
        OnSignalRStateChanged: Me.OnSignalRStateChanged,
        _tIncrementarBullet: Me.IncrementarBullet
    };

    //Object.defineProperties(_ActivityMonitor,
    //    {
    //        'Prop1': {
    //            get: () => {
    //                return x;
    //            }
    //        },
    //        'Prop2': {
    //            get: () => {
    //                return y;
    //            },
    //            set: (value) => { }
    //        }
    //    });

    if (AutoInit) {
        Me.Init();
    }

    return _ActivityMonitor;
}