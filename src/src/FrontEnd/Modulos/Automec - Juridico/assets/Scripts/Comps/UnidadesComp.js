const UnidadesCompControl = function (JSCore, $, AutoInit = true) {

    let _Alterado = false;
    let _$ModalContainer;
    let _Modal;
    let _TXTAddNome;

    const _Templates = window.Templates.Juridico.Componentes.Unidades;

    const Me = {
        Init: () => {

            Me.BindEvents();

        },
        BindEvents: () => {
            $('.js-btn-unidades').on('click', Me.AbrirModalDeUnidades);
        },
        BindModalEvents: ($Container) => {

            JSCore.Utils.LaddaBind($Container);
            $('.js-btn-add-unidades').on('click', Me.AdicionarUnidade);
            $(_TXTAddNome).on('keyup', Me.OnAddTextKeyUp);

        },
        BindGridEvents: () => {

            const $Grid = $('#GridUnidades');
            $('.action-button', $Grid).on('click', Me.onActionButtonClick);
        },
        AbrirModalDeUnidades: (e) => {

            JSCore.Utils.LaddaStop(e);

            const $ModalContents = $(_Templates.ObterModalUnidades());
            //const $ModalContents = $($('#ModalUnidades').html());
            _$ModalContainer = $ModalContents;

            _Modal = JSCore.Popup.Modal.Show(
                $ModalContents,
                'Gerenciar Unidades',
                false,
                () => {
                    _TXTAddNome = $('#txtAddUnidadeNome')[0];
                    Me.CarregarUnidades();
                    Me.BindModalEvents(_$ModalContainer);
                    _Alterado = false;
                },
                null,
                () => {
                    if (_UnidadeComp.SyncCallBack && typeof (_UnidadeComp.SyncCallBack) === 'function') {
                        _UnidadeComp.SyncCallBack(_Alterado, Me.ObterbjetosDoGrid());
                    }
                }
            );

        },
        CarregarUnidades() {

            const EndPoint = JSCore.API.MapEndPoint(1, '/juridico/unidades');

            JSCore.API.Get(EndPoint,
                JSCore.API.Token,
                () => {
                    return JSCore.Lock($('.data-wrap', _$ModalContainer));
                },
                (sucesso, dados, exData) => {

                    exData.UnLock();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados),
                            'Não foi possível obter as unidades.');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    $('.loading').removeClass('loading');
                    Me.MontarGrid(dados.data);


                });

        },
        MontarGrid: (Unidades) => {
            Unidades.forEach((o) => {
                Me.AdicionarGridRow(o);
            });

            Me.BindGridEvents();
        },
        AdicionarUnidade: () => {

            if (_TXTAddNome.value.superTrim().length === 0) {
                setTimeout(() => {
                    $('.js-btn-add-unidades')[0].spin.stop();
                }, 100);
                return;
            }

            const EndPoint = JSCore.API.MapEndPoint(1, '/juridico/unidade');

            const Unidade = {
                nome: _TXTAddNome.value
            }

            JSCore.API.PostJson(EndPoint,
                JSCore.API.Token,
                Unidade,
                () => {
                    _TXTAddNome.disabled = true;
                },
                (sucesso, dados) => {

                    $('.js-btn-add-unidades')[0].spin.stop();
                    _TXTAddNome.disabled = false;

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) { dados = dados.payload; }

                    const $Row = Me.AdicionarGridRow(dados.data);
                    $('.action-button', $Row).on('click', Me.onActionButtonClick);

                    _TXTAddNome.value = '';
                    _Alterado = true;
                });


        },
        onActionButtonClick: (e) => {
            const El = e.currentTarget;

            const $TR = Me.ObterTR(El);

            switch (El.dataset.action) {
                case 'editar':
                    Me.EditarRow($TR);
                    break;
                case 'cancelar':
                    Me.FecharEdicao($TR, false);
                    break;
                case 'confirmar':
                    Me.OnConfirmarAlteracao($TR);
                    break;
                case 'excluir':
                    Me.ExcluirUnidade($TR);
                    break;
            }
        },
        AdicionarGridRow: (Unidade) => {

            const $Row = $(_Templates.ObterUnidadeGridRow(Unidade));
            $('#GridUnidades>tbody').append($Row);

            return $Row;

        },
        ObterTR: (Elemento) => {
            return $(Elemento).closest('tr');
        },
        EditarRow: ($TR) => {


            const $TD = $TR.children('.td-nome');
            const $Span = $('.js-unidade-nome', $TD);

            const Input = document.createElement('input');
            Input.setAttribute('type', 'text');
            Input.setAttribute('value', $Span.text());
            Input.classList.add('js-nj-edit-input');
            Input.classList.add('form-control');
            Input.classList.add('d-none');

            $TD.append(Input);

            $('.js-unidade-nome', $TD).addClass('d-none');
            $(Input).on('keyup', Me.onItemInputKeyUp).removeClass('d-none')[0].focus();

            Me.TrocarActionButtons($TR, true);

        },
        TrocarActionButtons: ($TR, EditMode) => {


            if (EditMode) {
                $('.js-act-edit', $TR).removeClass('fa-pencil js-act-edit').addClass('fa-check js-act-confirm text-success').attr(
                    {
                        'title': 'Confirmar',
                        'data-action': 'confirmar'
                    });

                $('.js-act-delete', $TR).removeClass('fa-trash js-act-delete').addClass('fa-cancel js-act-cancel').attr(
                    {
                        title: 'Cancelar',
                        'data-action': 'cancelar'
                    });

            } else {

                $('.js-act-confirm', $TR).removeClass('fa-check js-act-confirm text-success').addClass('fa-pencil js-act-edit').attr(
                    {
                        'title': 'Editar',
                        'data-action': 'editar'
                    });

                $('.js-act-cancel', $TR).removeClass('fa-cancel js-act-cancel').addClass('fa-trash js-act-delete').attr(
                    {
                        'title': 'Excluir',
                        'data-action': 'excluir'
                    });


            }


        },
        onItemInputKeyUp: (e) => {

            const KeyCode = e.keyCode || e.which;
            if (KeyCode === 13) {

                if (e.currentTarget.value.superTrim().length === 0) {
                    return;
                }

                const $TR = Me.ObterTR(e.currentTarget);
                Me.SalvarObjeto($TR, Me.ObterObjetoDaTR($TR));
                return;
            }


            if (KeyCode === 27) {
                const $TR = $(e.currentTarget).closest('.js-grid-tr');
                Me.FecharEdicao($TR, false);
            }

        },
        ObterObjetoDaTR: ($TR) => {

            const $Input = $('.td-nome input', $TR);
            var Texto = ($Input.length > 0) ? $Input.val() : $('.js-unidade-nome', $TR).text();

            return {
                registroID: parseInt($TR.get(0).dataset.registroId),
                nome: Texto
            }

        },
        SalvarObjeto: ($TR, Unidade) => {

            const EndPoint = JSCore.API.MapEndPoint(1, `/juridico/unidade/${Unidade.registroID}`);

            JSCore.API.PutJson(EndPoint,
                JSCore.API.Token,
                Unidade,
                () => {
                    return {
                        Locker: JSCore.Lock($TR, 'Salvando...', true, 30),
                        $TR: $TR
                    };

                },
                (sucesso, dados, exData) => {


                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        exData.Locker.UnLock();
                        return;
                    }

                    if (dados.payload) { dados = dados.payload; }

                    exData.Locker.UnLock();

                    $('.td-nome input').val(dados.data.nome);
                    Me.FecharEdicao(exData.$TR, true);
                    _Alterado = true;
                });

        },
        FecharEdicao: ($TR, Confirmar) => {

            const $TD = $TR.children('.td-nome');
            const $Input = $('input', $TD);
            const $Span = $('.js-unidade-nome', $TD);

            const Texto = (Confirmar) ? ($Input.val() ?? $Span.text()) : $Span.text();

            $Span.text(Texto);
            $Input.remove();
            $Span.removeClass('d-none');

            Me.TrocarActionButtons($TR, false);

        },
        OnAddTextKeyUp: (e) => {

            const KeyCode = e.keyCode || e.which;
            if (KeyCode === 13) {

                if (e.currentTarget.value.superTrim().length === 0) {
                    return;
                }

                Me.AdicionarUnidade();
                return;
            }


            if (KeyCode === 27) {
                $(_TXTAddNome).val('')[0].focus();
            }
        },
        ExcluirUnidade: ($TR) => {


            JSCore.Popup.Confirm(
                'Deseja realmente excluir esta unidade?<br><br>Todos os processos que utilizam essa unidade ficarão sem referência.',
                (Sucesso, ExData) => {
                    if (Sucesso) { Me.ProcessarExclusao(ExData); }
                },
                'Excluir Unidade',
                $TR,
                1);

        },
        ProcessarExclusao: ($TR) => {

            const RegistroID = Me.ObterObjetoDaTR($TR).registroID;

            const EndPoint = JSCore.API.MapEndPoint(1, `/juridico/unidade/${RegistroID}`);

            JSCore.API.Delete(EndPoint,
                JSCore.API.Token,
                null,
                () => {
                    return {
                        Locker: JSCore.Lock($TR, 'Excluindo...', true, 30),
                        $TR: $TR
                    };
                },
                (sucesso, dados, ExData) => {

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        ExData.Locker.UnLock();
                        return;
                    }

                    if (dados.payload) { dados = dados.payload; }

                    ExData.$TR.remove();
                    _Alterado = true;
                });

        },
        OnConfirmarAlteracao: ($TR) => {

            const $TD = $TR.children('.td-nome');
            const $Input = $('input', $TD);

            if ($Input.length === 0) return;

            if ($Input.val().length === 0) {
                $Input[0].focus();
                return;
            }


            Me.SalvarObjeto($TR, Me.ObterObjetoDaTR($TR));


        },
        ObterbjetosDoGrid: () => {

            const TRs = $('#GridUnidades tr').get();
            if (TRs.length === 0) return [];

            const Ret = [];

            TRs.forEach(x => {
                Ret.push(Me.ObterObjetoDaTR($(x)));
            });

            return Ret;
        }
    };

    // Retorno de Objeto

    const _UnidadeComp = {
        Init: Me.Init,
        SyncCallBack: null
    };


    if (AutoInit) {
        Me.Init();
    }

    return _UnidadeComp;
}