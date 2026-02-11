import { FoneMgrTemplate as _Template } from '../../Templates/Chassi.js';
import TelStatusMgrHelperControl from './TelStatusHelper.js';

const TelefoneMgrControl = function (JSCore, $, Container, AutoInit = true) {

    //Task: Confirmar Telefone
    //xTask: Invalidar Telefone
    //Task: Invalidar Contatos (Não é Proprietário)

    const _StatusHelper = new TelStatusMgrHelperControl(JSCore, $);

    //###Eventos
    // tel_invalidado   => Disparado quando um telefone é invalidado
    //                      canal=> Canal referente (atualizado) da invalidação

    // tel_validado     => Disparado quando um telefone é validado
    //                      canal=> Canal referente (atualizado) da invalidação

    // nova_indicacao   => Disparado quando um telefone é validado
    //                     contatos=> todos os contatos da convocação

    const INDICACAO_STATUS_NUMERO = 7; //<= Status do enum que representa indicação

    const _$Container = $(Container);
    const _Controles = {};

    let _$ModalContent;
    let _CurrModal = null;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $('.js-action-button', _$Container).on('click', Me.OnActionButtonClick);
        },
        OnActionButtonClick: (e) => {
            Me.ExibirModal(e.currentTarget.dataset.action.toLowerCase() === 'confirm', e);
        },
        ExibirModal: (Confirmado, e) => {

            const Opts = (Confirmado) ? PageInfo.TelConfirmacoesPositivas : PageInfo.TelConfirmacoesNegativas;
            const FoneID = $(e.currentTarget).closest('.js-fone-container')[0].dataset.registroId;

            _$ModalContent = $(_Template.ModalDeStatus(Opts, !Confirmado));
            _$ModalContent.attr('data-fone-id', FoneID);

            _CurrModal = JSCore.Popup.Modal.Show(_$ModalContent, 'Resultado do Contato', false /*Volatil*/,
                () => {
                    JSCore.Utils.LaddaBind(_$ModalContent)

                    $('#btnAlterarStatus').on('click', Me.OnBtnProcessarStatusClick);
                    $('#cmbMotivoStatus').on('change', Me.OnMotivoInvalidacaoChange);
                },
                null, /* <= Show CallBack */
                null, /* <= Closing CallBack */
                null, /* <= Closed CallBack */
                {
                    //IziOptions https://izimodal.marcelodolza.com/#:~:text=via%20data%2Dattrs.-,Options,-Default%20Options%20(53
                    width: '900px',
                    subtitle: ''
                });

        },
        OnBtnProcessarStatusClick: (e) => {

            const Action = e.currentTarget.dataset.action.toLowerCase();

            if (!Validador.Validar('#VFormModal')) {
                e.currentTarget.spin.stop();
                return;
            }

            if (!_StatusHelper.Validar()) {
                e.currentTarget.spin.stop();
                return;
            }

            const Selecao = JSCore.Combos.ObterSelecao('#cmbMotivoStatus');
            const Params = {
                tipoDeResultado: parseInt(Selecao.value),
                DadosAdicionais: _StatusHelper.ObterParams()
            };

            const FoneID = Me.ObterTelefoneID();
            const EndPoint = JSCore.API.MapEndPoint(1, `recall/convocacao/${PageInfo.convocacaID}/contatoefetuado/telefone/${FoneID}`);

            JSCore.API.PostJson(EndPoint,
                JSCore.API.Token,
                Params,
                () => {
                    $('.iziModal-header-buttons').addClass('disabled');

                    setTimeout(Me.ExibirProgressBar, 10000);
                    return Action;
                },
                (sucesso, dados, ExData) => {

                    $('.iziModal-header-buttons').removeClass('disabled');
                    $('#btnAlterarStatus')[0].spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    window.location.reload();
                });

        },
        OnMotivoInvalidacaoChange: (e) => {

            const Selecao = JSCore.Combos.ObterSelecao(e.currentTarget);
            _StatusHelper.MontarUIDoStatus(Selecao.value, $('#VFormModal .js-extra-form'));
            //$('.js-indicacao', _$ModalContent).toggleClass('d-none', Selecao.value !== INDICACAO_STATUS_NUMERO.toString())
        },
        ObterTelefoneID: () => {
            return parseInt(_$Container[0].dataset.registroId);
        },
        ExibirProgressBar: () => {
            $('.js-demorado').removeClass('d-none');
        }
    };

    // Retorno de Objeto

    const _TelefoneMgr = {
        Init: Me.Init
    };

    Object.defineProperties(_TelefoneMgr,
        {
            'TelefoneID': {
                get: () => {
                    return Me.ObterTelefoneID();
                }
            }
        });

    if (AutoInit) {
        Me.Init();
    }

    return _TelefoneMgr;
}

export default TelefoneMgrControl;