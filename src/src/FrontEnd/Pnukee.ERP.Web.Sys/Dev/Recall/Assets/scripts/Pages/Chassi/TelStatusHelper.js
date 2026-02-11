import { FoneMgrTemplate as _Template } from '../../Templates/Chassi.js';

const TelStatusHelperControl = function (JSCore, $, AutoInit = true) {

    // Armazena a função de validação;
    let _Validator = null;
    // Armazena a função de Obtenção de parâmetros
    let _ParamsGetter = null;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {

        },
        MontarUIDoStatus: (Status, UIContainer) => {

            _Validator = null;
            _ParamsGetter = null;

            if (!Status) {
                $(UIContainer).html('');
                return;
            }

            const $Html = $(_Template.Status[`_${Status}_Status`].apply());
            $(UIContainer).html('').append($Html);
            if (Me[`StatusSet_${Status}`]) {
                Me[`StatusSet_${Status}`].apply($Html)
            }

        },
        Validar: () => {

            if (!_Validator) return true;
            return _Validator();

        },
        ValidarDataAgendamento: () => {
            if (!$('#AgendamentDataPicker')[0].datepicker.getDate()) {
                JSCore.Popup.Toast.Alerta('É necessário escolher a data do agendamento.', 'Ação necessária');
                return false;
            }
            return true;
        },
        ObterParams: () => {

            //_ParamsGetter é definido em cada StatusSet_*

            if (!_ParamsGetter) return null;
            return _ParamsGetter();
        },
        ObterParamsDeAgendamento: () => {

            return {
                DataDeAgendamento: $('#AgendamentDataPicker')[0].datepicker.getDate()
            }

        },
        ObterParamsDeIndicacao: () => {
            return {
                telefone: $('#txtTelefoneIndicado').val(),
                nome: $('#txtNomeIndicado').val()
            }
        },
        ObterParamsRecallExterno: () => {
            return {
                concessionaria: $('#txtConcessionaria').val(),
                cidade: $('#txtCidade').val(),
                Descricao: $('#txtDetalhesStatus').val()
            }
        },
        ObterObservacoes: () => {
            return {
                Descricao: $('#txtDetalhesStatus').val(),
            }
        },
        StatusSet_1: (Html) => {
            JSCore.Masks.Telefone('#txtTelefoneIndicado');
            _ParamsGetter = Me.ObterParamsDeIndicacao;
        },
        StatusSet_2: (Html) => {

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
            el.datepicker.setDate({ clear: true })

            _Validator = Me.ValidarDataAgendamento;
            _ParamsGetter = Me.ObterParamsDeAgendamento;

        },
        StatusSet_3: (Html) => {
            _ParamsGetter = Me.ObterObservacoes;
        },
        StatusSet_4: (Html) => {
            _ParamsGetter = Me.ObterObservacoes;
        },
        StatusSet_5: (Html) => {
            _ParamsGetter = Me.ObterParamsRecallExterno;
        },
        StatusSet_6: (Html) => {
            _ParamsGetter = Me.ObterObservacoes;
        },
        StatusSet_7: (Html) => {
            _ParamsGetter = Me.ObterObservacoes;
        },
        StatusSet_8: (Html) => {
            _ParamsGetter = Me.ObterObservacoes;
        },
        StatusSet_51: (Html) => {
            _ParamsGetter = Me.ObterObservacoes;
        },
        StatusSet_52: (Html) => {
            _ParamsGetter = Me.ObterObservacoes;
        },
        StatusSet_53: (Html) => {
            _ParamsGetter = Me.ObterObservacoes;
        }
    };

    // Retorno de Objeto
    const _TelStatusHelper = {
        Init: Me.Init,
        MontarUIDoStatus: Me.MontarUIDoStatus,
        Validar: Me.Validar,
        ObterParams: Me.ObterParams
    };

    /*
    Object.defineProperties(_TelStatusHelper,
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

    return _TelStatusHelper;
}
export default TelStatusHelperControl;