/*jshint esversion: 6 */
import ContatoControl from './ContatoMgr.js';
import AgendamentoControl from "./AgendamentoMgr.js";

const ChassiControl = function (JSCore, $, ChassiID, AutoInit = true) {

    //xTask: Iniciar uma convocação;

    const _Controles = {};
    const Me = {
        Init: () => {
            Me.IniciarControles();
            Me.BindEvents();
        },
        BindEvents: () => {
            $('#BtnInitConvocacao').on('click', Me.IniciarConvocacao);
            $('#btnAddObs').on('click', Me.OnAddObsClick);

            for (const Contato of _Controles.Contatos) {
                $(Contato).on('novo_contato', () => {
                    _Controles.Contatos.push(Contato);
                });
                $(Contato).on('tel_validado', Me.OnTelValidado);
            }

            $('#BtnReport').on('click', Me.EmitirReport)
        },
        IniciarControles: () => {

            _Controles.Contatos = [];
            const $ContatosContainer = $('.js-contato-info');
            $ContatosContainer.each((_, o) => {
                _Controles.Contatos.push(new ContatoControl(JSCore, $, o));
            });
            _Controles.Agendamento = new AgendamentoControl(JSCore, $);

        },
        IniciarConvocacao: () => {

            const EndPoint = JSCore.API.MapEndPoint(1, `/recall/veiculo/${ChassiID}/convocar`);

            JSCore.API.PostJson(EndPoint,
                JSCore.API.Token,
                null,
                () => {
                },
                (sucesso, dados) => {

                    $('#BtnInitConvocacao')[0].spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    window.location.reload();

                });
        },
        OnAddObsClick: (e) => {

            if (!Validador.Validar('#CardObs')) {
                e.currentTarget.spin.stop();
                return;
            }

            const EndPoint = JSCore.API.MapEndPoint(1, `/recall/agendamento/${window.PageInfo.convocacaID}/observacao`);

            JSCore.API.PostForm(EndPoint,
                JSCore.API.Token,
                { Observacao: $('#txtConvInfo').val() },
                () => {
                },
                (sucesso, dados) => {

                    $('#btnAddObs')[0].spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    window.location.reload();
                });

        },
        EmitirReport: (e) => {

            const EndPoint = JSCore.API.MapEndPoint(1, `/recall/veiculo/${ChassiID}/relatorio`);

            JSCore.API.Get(EndPoint,
                JSCore.API.Token,
                () => {
                    return `Relatório De Convocação do Veículo ${ChassiID}.pdf`;
                },
                (sucesso, dados, ExData) => {

                    $('#BtnReport')[0].spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    const blob = new Blob([dados.payload], { type: dados.type || 'application/octet-stream' });
                    var filename = ExData;

                    const blobURL = window.URL.createObjectURL(blob);
                    const tempLink = document.createElement('a');
                    tempLink.style.display = 'none';
                    tempLink.href = blobURL;
                    tempLink.setAttribute('download', filename);

                    if (typeof tempLink.download === 'undefined') {
                        tempLink.setAttribute('target', '_blank');
                    }

                    document.body.appendChild(tempLink);
                    tempLink.click();
                    document.body.removeChild(tempLink);

                    setTimeout(() => {
                        // Para Firefox é necessario um delay para revogar o objeto de Url
                        window.URL.revokeObjectURL(blobURL);
                    }, 100);
                });

        }
    };

    // Retorno de Objeto

    const _Chassi = {
        Init: Me.Init
    };

    if (AutoInit) {
        Me.Init();
    }

    return _Chassi;
}
JSCore.Pronto((JSCore, $) => {

    window.Chassi = new ChassiControl(JSCore, $, window.PageInfo.chassiID);

});