const LoginControl = function (JSCore, $, AutoInit = true) {

    const Me = {
        Init: () => {

            Me.BindEvents();


        },
        BindEvents: () => {

            $('#BtnLogin').on('click', Me.Login);
            $('#txtUsername')[0].focus();

        },
        Login: () => {

            if (!Validador.Validar($('#VForm'))) {
                $('#BtnLogin').get(0).spin.stop();
                return;
            }

            const Credenciais = {
                usuario: $('#txtUsername').val(),
                senha: $('#txtSenha').val()
            }

            Me.ProcessarLogin(Credenciais);
        },
        ProcessarLogin: () => {

            const EndPoint = JSCore.API.MapEndPoint(1, '/identidades/criarsessao');

            JSCore.API.PostForm(EndPoint,
                null,
                {
                    usuario: $('#txtUsername').val(),
                    senha: $('#txtSenha').val()
                },
                () => { },
                (sucesso, dados) => {

                    if (!sucesso) {
                        $('#BtnLogin').get(0).spin.stop();
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    document.cookie = window.FrontConfigs.sck + '=' + dados.payload.data.token + ';path=/';
                    location.href = dados.payload.data.homePage;

                });

        }
    };

    // Retorno de Objeto

    const _Login = {
        Init: Me.Init
    };

    if (AutoInit) {
        Me.Init();
    }

    return _Login;
}

window.JSCore.Pronto((JSCore, $) => {

    window.Login = new LoginControl(JSCore, $);

});