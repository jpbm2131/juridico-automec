const UserUnicoValidator = {
    Nome: 'UserUnico',
    Error: 'Informe um e-mail válido',
    Validar: (elemento, value, validador, validadorObj, Options) => {

        if (!validadorObj.ValidadorAtribuido) return true;

        if (! /^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$/.test(value)) {
            validador.Error = 'Informe um e-mail válido';
            return false;
        };

        var Valido = false;

        try {

            //Método de chamada Sincrono
            var xhttp = new XMLHttpRequest();
            xhttp.onreadystatechange = function () {
                if (this.readyState === 4) {

                    if (this.status === 200) {
                        const Dados = JSON.parse(this.responseText);
                        Valido = Dados.data.valido;
                        if (!Valido) {
                            validadorObj.Error = 'Já existem um operador cadastrado com este e-mail';
                        }
                    } else {
                        validadorObj.Error = 'Não foi possível validar o nome de usuário no momento';
                        throw 'Não foi possivel processar a requisição';
                    }
                }
            };

            var Endpoint = JSCore.API.MapEndPoint(1, '/identidades/validarusername');
            Endpoint = Endpoint + '?Username=' + escape(value);

            if (elemento.dataset.validatorIgnorarId && !isNaN(elemento.dataset.validatorIgnorarId)) {
                Endpoint = Endpoint + '&IgnorarParaID=' + elemento.dataset.validatorIgnorarId;
            }

            xhttp.open('GET', Endpoint, false);
            xhttp.setRequestHeader('Authorization', 'token ' + JSCore.API.Token);
            xhttp.send();

        } catch (e) {

            console.error('Não foi possivel processar a requisição', e);
            validadorObj.Error = 'Não foi possível efeuar a validação';
            Valido = false;

        }

        return Valido;
    },
    AplicarValidacao(elemento, validador) {
        const v = elemento.dataset.validator ?? '';
        return v === validador;
    }
}

window.Validador.AdicionarValidador(UserUnicoValidator);