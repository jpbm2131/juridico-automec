
/*jshint esversion: 6 */

function RedefSenhaControl(JSCore, $) {


    const Me = {
        Init: () => {
            $('#BtnAcao').on('click', Me.OnAcaoClick);
        },
        OnAcaoClick: (e) => {

            if (!Validador.Validar($('#VForm'))) {
                $('#BtnAcao').get(0).spin.stop();
                return;
            }

            const EndPoint = JSCore.API.MapEndPoint(1, '/identidades/definirsenha');
            JSCore.API.PutForm(EndPoint, JSCore.API.Token, { senha: $('#txtSenha').val() },
                () => { },
                (sucesso, dados) => {

                    $('#BtnAcao').get(0).spin.stop();

                    if (!sucesso) {
                        JSCore.Mensagens.Toast.Erro('Ocorreu um erro definindo a senha', 'Erro');
                        return;
                    }

                    window.location.href = window.homepage;
                },
                'JSON');


        }
    };

    return {
        Init: Me.Init
    };

}
window.JSCore.Pronto((JSCore, $) => {

    window.RedefSenha = new RedefSenhaControl(JSCore, $);
    window.RedefSenha.Init();

});
