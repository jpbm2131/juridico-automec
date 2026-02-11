const SignalRManagerControl = function (JSCore, $, AutoInit = true) {


    //ENUMS
    let ENUMConexaoState = {};

    (function (ConexaoState) {
        ConexaoState[ConexaoState['Indefinido'] = 0] = 'Indefinido';
        ConexaoState[ConexaoState['Conectado'] = 1] = 'Conectado';
        ConexaoState[ConexaoState['Erro'] = 2] = 'Erro';
        ConexaoState[ConexaoState['Reconectando'] = 3] = 'Reconectando';

    })(ENUMConexaoState);

    let _RegistroOk = false;
    let _SRConexao = null;
    const _Observers = [];
    let _CurConexaoState = ENUMConexaoState.Indefinido;

    const Me = {
        Init: () => {

            Me.BindEvents();
            Me.IniciarConexao();

        },
        BindEvents: () => { },
        IniciarConexao: () => {

            const SignalRLogLevel = (JSCore.IsDebugMode) ? window.signalR.LogLevel.Warning : window.signalR.LogLevel.Error;

            const SToken = (window.FrontConfigs.Sessao) ? `?s=${window.FrontConfigs.Sessao.PipeToken}` : '';

            _SRConexao = new window.signalR
                .HubConnectionBuilder()
                .withUrl("/srpipe" + SToken)
                .configureLogging(SignalRLogLevel)
                .withAutomaticReconnect()
                .build();

            _SRConexao.start().then(Me.OnConexaoEstabelecida).catch(Me.OnErroDeConexao);
        },
        OnConexaoEstabelecida: () => {

            if (!_RegistroOk) {
                _SRConexao.invoke('Register', _SRConexao.connection.connectionId);
            }
            _CurConexaoState = ENUMConexaoState.Conectado;

            Me.NotificarObservers(_CurConexaoState);

        },
        OnErroDeConexao: (Erro) => {

            _CurConexaoState = ENUMConexaoState.Erro;
            Me.NotificarObservers(_CurConexaoState, Erro);

        },
        OnReconectando: () => {

            _CurConexaoState = ENUMConexaoState.Reconectando;
            Me.NotificarObservers(_CurConexaoState, Erro);
        },
        //Registra Observer Client para monitoramento do status da conexão
        RegistrarClienteObserver: (Cliente) => {
            if (Cliente.SRConnectionObserverID) return;
            Cliente.SRConnectionObserverID = JSCore.GUID();
            _Observers.push(Cliente);
        },
        RegistrarConsumoDeEvento: (Evento, CallBack) => {
            _SRConexao.on(Evento, CallBack);
        },
        NotificarObservers: (ConexaoState, Erro) => {

            _Observers.forEach((o) => {
                if (!o) return;
                const EntryPoint = o.OnSignalRStateChanged;
                if (EntryPoint && typeof (EntryPoint) === 'function') {
                    try {
                        EntryPoint(ConexaoState, Erro);
                    } catch (e) {
                        console.error('Ocorreu um erro no Observer SignalR', o, e);
                    }

                }
            });

        }
    };

    // Retorno de Objeto

    const _SignalRManager = {
        Init: Me.Init,
        RegistrarClienteObserver: Me.RegistrarClienteObserver,
        On: Me.RegistrarConsumoDeEvento
    };


    Object.defineProperties(_SignalRManager,
        {
            'Conexao': {
                get: () => {
                    return _SRConexao;
                }
            },
            'State': {
                get: () => {
                    return _CurConexaoState;
                }
            },
            'States': {
                get: () => {
                    return ENUMConexaoState;
                }
            }
        });

    if (AutoInit) {
        Me.Init();
    }

    return _SignalRManager;
}

