/*jshint esversion: 6 */
import TelefoneMgrControl from "./TelefoneMgr.js";
import {ContatoMgrTemplate as _Template} from '../../Templates/Chassi.js';

const ContatoControl = function (JSCore, $, ContatoContainer, AutoInit = true) {

    //Task: Gerenciar Telefones

    //###Eventos
    // novo_contato => Disparado quando um novo contato é adicionado
    //                 contatoMgr=> Uma nova instância desse objeto referente ao contato adicionado

    const _$Container = $(ContatoContainer);
    const _Controles = {};

    const Me = {
        Init: () => {
            Me.IniciarControles();
            Me.BindEvents();
        },
        BindEvents: () => {

            for (const TelCnt of _Controles.Telefones) {
                $(TelCnt).on('tel_invalidado', Me.OnTelInvalidado);
                $(TelCnt).on('tel_validado', Me.OnTelValidado);
                $(TelCnt).on('nova_indicacao', Me.OnNovaConvocacao);
            }

            $('.js-btn-pesquisa', _$Container).on('click', Me.OnBtnAlterarStatusClick);

        },
        IniciarControles: () => {

            _Controles.Telefones = [];
            $('.js-fone-container', _$Container).each((_, o) => {
                _Controles.Telefones.push(new TelefoneMgrControl(JSCore, $, o))
            });

        },
        OnTelInvalidado: (e) => {
            const Historico = e.canal.historico[e.canal.historico.length - 1]
            Me.AdicionarHistorico(e.canal, Historico);
            $('.js-btn-pesquisa').removeClass('disabled');
        },
        AdicionarHistorico(Canal, Historico) {
            const $Row = $(_Template.ObterHistoricoRow(Canal.telefone, Historico));
            $('.js-tbl-hist-canais tbody').append($Row).closest('table').removeClass('d-none');
        },
        OnNovaConvocacao: function (e) {

            const Contatos = e.contatos;
            const DivContatos = $('.js-contato-info').toArray();

            const PageIDs = DivContatos.map(x => {
                return parseInt(x.dataset.registroId);
            }, []);

            const ContIDs = Contatos.map(x => {
                return x.registroID
            }, []);

            const NovosIDs = ContIDs.map(x => {
                return (PageIDs.indexOf(x) === -1) ? x : null;
            }, []).filter(x => (!!x));

            const NovosContatos = e.contatos.filter(x => NovosIDs.indexOf(x.registroID) >= 0);

            for (const Contato of NovosContatos) {

                const $Comp = $(_Template.ObterNovoCompContato(Contato));
                $('.js-contatos-container').append($Comp);

                const E = $.Event('novo_contato');
                E.contatoMgr = new ContatoControl(JSCore, $, $Comp);
                $(_Contato).trigger(E);

                App.initCardActions()
            }

        },
        OnBtnAlterarStatusClick(e) {
            $('.js-btn-pesquisa').addClass('disabled');

            const EndPoint = JSCore.API.MapEndPoint(1, `/recall/chassi/${PageInfo.chassiID}/atualizarproprietario`);

            JSCore.API.Get(EndPoint,
                JSCore.API.Token,
                () => {
                    return e;
                },
                (sucesso, dados, exData) => {

                    $('.js-btn-pesquisa').remove();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    $('.js-contato-info .collapse.show').removeClass('show');

                    Me.AdicionarNovoProprietario(dados.data);
                });
        },
        AdicionarNovoProprietario: (Contato) => {

            const $Comp = $(_Template.ObterNovoCompContato(Contato, true));
            $('.js-contatos-container').append($Comp);

            $('.collapse', $Comp).addClass('show');

            const E = $.Event('novo_contato');
            E.contatoMgr = new ContatoControl(JSCore, $, $Comp);
            $(_Contato).trigger(E);

            App.initCardActions()
        },
        OnTelValidado: (e) => {
            const E = $.Event('tel_validado');
            $(_Contato).trigger(E);
        }
    };

    // Retorno de Objeto
    const _Contato = {
        Init: Me.Init
    };

    /*
    Object.defineProperties(_Contato,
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

    return _Contato;
}
export default ContatoControl;