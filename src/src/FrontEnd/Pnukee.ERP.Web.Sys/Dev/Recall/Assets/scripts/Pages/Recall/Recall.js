const RecallControl = function (JSCore, $, RecallID, AutoInit = true) {

    const _Componentes = {};

    const Me = {
        Init: () => {
            Me.IniciarComponentes();
            Me.InitTab();
        },
        BindEvents: () => {

        },
        IniciarComponentes: () => {

            if (window.PageInfo.Permissoes.PermiteEditar) {
                _Componentes.TabCadastro = new TabCadastroControl(JSCore, $, RecallID);
            }
            if (window.PageInfo.Permissoes.PermiteUpload) {
                _Componentes.TabArquivos = new TabArquivosControl(JSCore, $, RecallID);
            }

            if (window.PageInfo.Permissoes.PermiteEnvioLista) {
                _Componentes.TabArquivos = new TabListaControl(JSCore, $, RecallID);
            }

        },
        InitTab: () => {
            $('#MainTabs>.nav-item:first-child a')[0].click();
        }
    }

    // Retorno de Objeto

    const _RecallCnt = {
        Init: Me.Init
    };

    //Object.defineProperties(_RecallCnt,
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
    //            set: (value) => {
    //            }
    //        }
    //    });

    if (AutoInit) {
        Me.Init();
    }

    return _RecallCnt;
}
JSCore.Pronto((JSCore, $) => {


    window.Sentry.configureScope(scope => scope.setTransactionName('Recall'));

    const Toast = window.localStorage.getItem('toast');
    const JToast = JSCore.Popup.Toast;
    if (Toast) {
        const T = JSON.parse(Toast);
        switch (T.tipo) {
            case 'success':
                JToast.Sucesso(T.mensagem);
                break;
            case 'error':
                JToast.Sucesso(T.mensagem);
                break;
        }
        window.localStorage.removeItem('toast');
    }

    window.Recall = new RecallControl(JSCore, $, window.PageInfo.RecallID);
});