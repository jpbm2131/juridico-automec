import {AgendamentoMgrTemplate as _Template} from "../../Templates/Chassi.js";

const AgendamentoControl = function (JSCore, $, AutoInit = true) {

    const _$Container = $('.js-grid-agendamento');
    let _CurrModal;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $('.action-button', _$Container).on('click', Me.OnActionButtonClick)
        },
        OnActionButtonClick: (e) => {

            const ID = $(e.currentTarget).closest('tr')[0].dataset.registroId;

            switch (e.currentTarget.dataset.action.toLowerCase()) {
                case 'confirm':
                    Me.ConfirmarAgendamento(ID);
                    break;
                case 'cancel':
                    Me.InvalidarAgendamento(ID);
                    break;
            }
        },
        ConfirmarAgendamento: (ID) => {

            const $ModalContent = $(_Template.ModalConfAgendamento());
            $ModalContent.attr('data-agendamento-id', ID);

            _CurrModal = JSCore.Popup.Modal.Show($ModalContent, 'Confirmar Recall', false /*Volatil*/,
                () => {
                    JSCore.Utils.LaddaBind($ModalContent)

                    $('#btnConfirmaAgendamento').on('click', Me.OnConfirmarAgendamentoClick);
                    JSCore.Masks.Moeda('#txtOSValor');
                    // $('#cmbMotivoStatus').on('change', Me.OnMotivoInvalidacaoChange);

                },
                null, /* <= Show CallBack */
                null, /* <= Closing CallBack */
                null, /* <= Closed CallBack */
                {
                    //IziOptions https://izimodal.marcelodolza.com/#:~:text=via%20data%2Dattrs.-,Options,-Default%20Options%20(53
                    width: '400px',
                    subtitle: ''
                });
        },
        InvalidarAgendamento: (ID) => {

            const $ModalContent = $(_Template.ModalInvalidarAgendamento());
            $ModalContent.attr('data-agendamento-id', ID);

            _CurrModal = JSCore.Popup.Modal.Show($ModalContent, 'Invalidar Agendamento', false /*Volatil*/,
                () => {
                    JSCore.Utils.LaddaBind($ModalContent)

                    const el = $('#AgendamentDataPicker')[0];
                    el.datepicker = new Datepicker(el, {
                        container: el.parentElement,
                        buttonClass: 'btn',
                        daysOfWeekDisabled: [0],
                        language: 'pt-BR',
                        nextArrow: '&rarr;',
                        prevArrow: '&larr;',
                        minDate: new Date()
                    });
                    el.datepicker.setDate({clear: true});

                    $('#btnInvalidarAgendamento').on('click', Me.onInvalidarAgendamentoClick);
                    $('#cmbAgendamentoAction').on('change', Me.onAgendamentoActionChange);
                    JSCore.Masks.Moeda('#txtOSValor');
                    // $('#cmbMotivoStatus').on('change', Me.OnMotivoInvalidacaoChange);

                },
                null, /* <= Show CallBack */
                null, /* <= Closing CallBack */
                null, /* <= Closed CallBack */
                {
                    //IziOptions https://izimodal.marcelodolza.com/#:~:text=via%20data%2Dattrs.-,Options,-Default%20Options%20(53
                    width: '500px',
                    subtitle: ''
                });
        },
        OnConfirmarAgendamentoClick: (e) => {

            if (!Validador.Validar('#VFormModal')) {
                e.currentTarget.spin.stop();
                return;
            }

            const AgendamentoID = $(e.currentTarget).closest('#VFormModal')[0].dataset.agendamentoId;
            const EndPoint = JSCore.API.MapEndPoint(1, `/recall/agendamento/${AgendamentoID}/confirmar`);

            JSCore.API.PostJson(EndPoint,
                JSCore.API.Token,
                {
                    os: $('#txtOS').val(),
                    valor: JSCore.Utils.ToNum($('#txtOSValor').val())
                },
                () => {
                    return e.currentTarget;
                },
                (sucesso, dados, ExData) => {

                    ExData.spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    window.location.reload();
                    //TODO: Implementar Tratamento de resposta
                });

        },
        onAgendamentoActionChange: (e) => {
            const Valor = JSCore.Combos.ObterSelecao(e.currentTarget);
            $('.js-invagend-params-row').addClass('d-none');
            $('#Params' + Valor.value).removeClass('d-none');
        },
        onInvalidarAgendamentoClick: (e) => {

            if (!Validador.Validar('#VFormModal')) {
                e.currentTarget.spin.stop();
            }

            const AgendamentoID = $(e.currentTarget).closest('#VFormModal')[0].dataset.agendamentoId
            const EndPoint = JSCore.API.MapEndPoint(1, `/recall/convocacao/${PageInfo.convocacaID}/agendamento/${AgendamentoID}/invalidar`);

            const SelID = JSCore.Combos.ObterSelecao('#cmbAgendamentoAction');
            const Params = {
                DadosAdicionais: {}
            };

            if (SelID.value === '1') {

                const AgendamentoObj = $('#AgendamentDataPicker')[0].datepicker;
                if (!AgendamentoObj.getDate()) {
                    JSCore.Popup.Toast.Alerta('É necessário escolher a data do agendamento.', 'Ação necessária');
                    return false;
                }
                Params.TipoDeInvalidacao = 1;
                Params.DadosAdicionais.DataDeAgendamento = AgendamentoObj.getDate()

            } else {
                Params.TipoDeInvalidacao = 2;
                Params.DadosAdicionais.Descricao = $('#txtObs').val();
            }

            JSCore.API.PostJson(EndPoint,
                JSCore.API.Token,
                Params,
                () => {
                },
                (sucesso, dados) => {

                    //$Btn[0].spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    window.location.reload();

                });
        }
    };

    // Retorno de Objeto
    const _Agendamento = {
        Init: Me.Init
    };

    /*
    Object.defineProperties(_Agendamento,
        {
            'Prop1': {
                get: () => {
                    return x;
                }
            },
            'Prop2': {
                get: () => {
                    return y;
                },
                set: (value) => { }
            }
        });
    */

    if (AutoInit) {
        Me.Init();
    }

    return _Agendamento;
}
export default AgendamentoControl;