const ChatMonitorControl = function (JSCore, $, SignalRMgr, AutoInit = true) {

    const $IconContainer = $('#ChatMonitorIcon');

    const Me = {
        Init: () => {

            // ReSharper disable once VariableUsedInInnerScopeBeforeDeclared
            SignalRMgr.RegistrarClienteObserver(_ChatControl);

            Me.BindEvents();
        },
        BindEvents: () => { },
        IncrementarBullet: () => {

            let $CurrBullet = $('.js-chatmonitor-badge', $IconContainer);

            if ($CurrBullet.length === 0) {
                $CurrBullet = $(window.Templates.ObterChatBullet(0));
                $('.js-chat-mon-icon', $IconContainer).append($CurrBullet);
            }

            $CurrBullet.text(parseInt($CurrBullet.text()) + 1);
            window.PlaySound('#SoundNewChat');
        },
        OnSignalRStateChanged: (State, Erro) => {

            switch (State) {
                case SignalRMgr.States.Conectado:
                    console.log('Chat Monitor -> Conectado');
                    Me.OnConectado();
                    break;
                case SignalRMgr.States.Erro:
                    console.error('Chat Monitor -> Não Conectado', Erro);
                    break;
                case SignalRMgr.States.Reconectando:
                    console.warn('Chat Monitor -> Reconectando', Erro);
                    break;
            }


        },
        OnConectado: () => {
            SignalRMgr.On('OnNovaAtividade', Me.OnNovaAtividade);
        }
    };

    // Retorno de Objeto

    const _ChatControl = {
        Init: Me.Init,
        OnSignalRStateChanged: Me.OnSignalRStateChanged,
        _tIncrementarBullet: Me.IncrementarBullet
    };

    //Object.defineProperties(_ChatControl,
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

    return _ChatControl;
}
