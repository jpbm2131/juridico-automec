const TiposCompControl = function (JSCore, $, AutoInit = true) {

    let _TXTAddNome;
    let _Alterado = false;
    let _$ModalContainer;
    const _Templates = window.Templates.Juridico.Componentes.Tipos;

    if (!$.fn.TagColorPicker) {
        console.warn('É necessário incorporar o componente TagColorPicker');
    }

    let _Modal;

    const Me = {
        Init: () => {

            Me.BindEvents();

        },
        BindEvents: () => {

            $('.js-btn-tipos').on('click', Me.AbrirModal);

        },
        BindModalEvents: ($Container) => {

            JSCore.Utils.LaddaBind($Container);
            $('.js-tag-color-select', $Container).TagColorPicker({
                onChange: Me.OnCorTagAlterada,
                exibirSomentePaleta: true
            });

            $('.js-btn-add-tipo').on('click', Me.Adicionartipos);
        },
        AbrirModal: (e) => {

            JSCore.Utils.LaddaStop(e);

            const $ModalContents = $(_Templates.ObterModalTipos());
            //const $ModalContents = $($('#Modaltipos').html());
            _$ModalContainer = $ModalContents;

            _Modal = JSCore.Popup.Modal.Show(
                $ModalContents,
                'Gerenciar Tipos',
                false,
                () => {
                    _TXTAddNome = $('#txtAddNJNome')[0];
                    Me.Carregartiposs();
                    Me.BindModalEvents(_$ModalContainer);
                    $('.js-add-tag-color-select').TagColorPicker().RandomizeColor();
                    _Alterado = false;
                },
                null,
                () => {
                    if (_tiposComp.SyncCallBack && typeof (_tiposComp.SyncCallBack) === 'function') {
                        _tiposComp.SyncCallBack(_Alterado, Me.ObtertipossDoGrid());
                    }
                }
            );

        },
        BindGridEvents: () => {

            const $Grid = $('#tiposGrid');
            $('.js-tag-color-select', $Grid).TagColorPicker({
                onChange: Me.OnCorTagAlterada,
                exibirSomentePaleta: true
            });

            $('.action-button', $Grid).on('click', Me.onActionButtonClick);
        },
        OnCorTagAlterada: (el, bgCor, foreCor) => {

            if ($(el).hasClass('js-add-tag-color-select')) return;

            const $TR = $(el).closest('.js-grid-tr');
            Me.Salvartipos($TR, Me.ObtertiposDaTR($TR));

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
                    Me.Excluirtipos($TR);
                    break;
            }
        },
        Carregartiposs() {

            const EndPoint = JSCore.API.MapEndPoint(1, '/juridico/tipos');

            JSCore.API.Get(EndPoint,
                JSCore.API.Token,
                () => {
                    return JSCore.Lock('.js-grid');
                },
                (sucesso, dados, exData) => {

                    exData.UnLock();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados),
                            'Não foi possível obter os tipos de processo.');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    Me.MontarGrid(dados.data);

                    Me.ToggleEmpty(dados.data.length === 0);

                });

        },
        MontarGrid: (tiposs) => {

            tiposs.forEach((o) => {
                Me.AdicionarGridRow(o);
            });

            Me.BindGridEvents();
        },
        AdicionarGridRow: (NatJur) => {

            const $Row = $(_Templates.ObterTiposGridRow(NatJur));
            $('#tiposGrid>tbody').append($Row);

            return $Row;

        },
        ObtertiposDaTR: ($TR) => {

            const ColorComp = $('.js-tag-color-select', $TR)[0];

            const $Input = $('.td-tipo input', $TR);
            var Texto = ($Input.length > 0) ? $Input.val() : $('.js-tipo-nome', $TR).text();

            return {
                registroID: parseInt($TR.get(0).dataset.registroId),
                nome: Texto,
                tagBgColor: ColorComp.dataset.tagBgColor,
                tagFgColor: ColorComp.dataset.tagFgColor
            }

        },
        Salvartipos: ($TR, tipos) => {

            const EndPoint = JSCore.API.MapEndPoint(1, `/juridico/tipo/${tipos.registroID}`);

            JSCore.API.PutJson(EndPoint,
                JSCore.API.Token,
                tipos,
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

                    $('.td-tipo input').val(dados.data.nome);
                    Me.FecharEdicao(exData.$TR, true);
                    _Alterado = true;
                });

        },
        EditarRow: ($TR) => {


            const $TD = $TR.children('.td-tipo');
            const $Span = $('.js-tipo-nome', $TD);

            const Input = document.createElement('input');
            Input.setAttribute('type', 'text');
            Input.setAttribute('value', $Span.text());
            Input.classList.add('js-tipo-edit-input');
            Input.classList.add('form-control');
            Input.classList.add('d-none');

            $TD.append(Input);

            $('.js-tipo-nome', $TD).addClass('d-none');
            $(Input).on('keyup', Me.onItemInputKeyUp).removeClass('d-none')[0].focus();

            Me.TrocarActionButtons($TR, true);



        },
        onItemInputKeyUp: (e) => {

            const KeyCode = e.keyCode || e.which;
            if (KeyCode === 13) {

                if (e.currentTarget.value.superTrim().length === 0) {
                    return;
                }

                const $TR = Me.ObterTR(e.currentTarget);
                Me.Salvartipos($TR, Me.ObtertiposDaTR($TR));
                return;
            }


            if (KeyCode === 27) {
                const $TR = $(e.currentTarget).closest('.js-grid-tr');
                Me.FecharEdicao($TR, false);
            }

        },
        FecharEdicao: ($TR, Confirmar) => {

            const $TD = $TR.children('.td-tipo');
            const $Input = $('input', $TD);
            const $Span = $('.js-tipo-nome', $TD);

            const Texto = (Confirmar) ? ($Input.val() ?? $Span.text()) : $Span.text();

            $Span.text(Texto);
            $Input.remove();
            $Span.removeClass('d-none');

            Me.TrocarActionButtons($TR, false);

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
        ObterTR: (Elemento) => {
            return $(Elemento).closest('tr');
        },
        OnConfirmarAlteracao: ($TR) => {

            const $TD = $TR.children('.td-tipo');
            const $Input = $('input', $TD);

            if ($Input.length === 0) return;

            if ($Input.val().length === 0) {
                $Input[0].focus();
                return;
            }


            Me.Salvartipos($TR, Me.ObtertiposDaTR($TR));


        },
        Excluirtipos: ($TR) => {


            JSCore.Popup.Confirm(
                'Deseja realmente excluir este tipos Processual?<br><br>Todos os processos que utilizam este tipos ficarão sem referência.',
                (Sucesso, ExData) => {
                    if (Sucesso) { Me.ProcessarExclusao(ExData); }
                },
                'Excluir tipos',
                $TR,
                1);

        },
        ProcessarExclusao: ($TR) => {

            const tiposID = Me.ObtertiposDaTR($TR).registroID;

            const EndPoint = JSCore.API.MapEndPoint(1, `/juridico/tipos/${tiposID}`);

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

                    const $Parent = $TR.parent();
                    ExData.$TR.remove();

                    Me.ToggleEmpty($('tr', $Parent).length === 0);

                    _Alterado = true;
                });

        },
        ToggleEmpty: (Show) => {

            $('#Empytipos').toggleClass('d-none', !Show);
            $('#tiposGrid').toggleClass('d-none', Show).parent().toggleClass('centralize', Show).toggleClass('align-items-start', !Show);

        },
        Adicionartipos: (e) => {


            if (_TXTAddNome.value.superTrim().length === 0) {
                setTimeout(() => {
                    $('.js-btn-add-tipos')[0].spin.stop();
                }, 100);
                return;
            }

            const ColorComp = $('.js-add-tag-color-select')[0];

            const EndPoint = JSCore.API.MapEndPoint(1, '/juridico/tipo');

            const tipo = {
                nome: _TXTAddNome.value,
                tagBgColor: ColorComp.dataset.tagBgColor,
                tagFgColor: ColorComp.dataset.tagFgColor
            }

            JSCore.API.PostJson(EndPoint,
                JSCore.API.Token,
                tipo,
                () => {
                    ColorComp.setAttribute('style', 'pointer-events: none;');
                    _TXTAddNome.disabled = true;
                },
                (sucesso, dados) => {

                    $('.js-btn-add-tipo')[0].spin.stop();
                    ColorComp.setAttribute('style', '');
                    _TXTAddNome.disabled = false;

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) { dados = dados.payload; }

                    const $Row = Me.AdicionarGridRow(dados.data);

                    $('.js-tag-color-select', $Row).TagColorPicker({
                        onChange: Me.OnCorTagAlterada,
                        exibirSomentePaleta: true
                    });

                    $('.action-button', $Row).on('click', Me.onActionButtonClick);

                    Me.ToggleEmpty(false);
                    _TXTAddNome.value = '';
                    $('.js-add-tag-color-select').TagColorPicker().RandomizeColor();
                    _Alterado = true;
                });

        },
        ObtertipossDoGrid: () => {

            const TRs = $('#tiposGrid tr').get();
            if (TRs.length === 0) return [];

            const Ret = [];

            TRs.forEach(x => {
                Ret.push(Me.ObtertiposDaTR($(x)));
            });

            return Ret;

        }
    }

    // Retorno de Objeto

    const _tiposComp = {
        Init: Me.Init,
        SyncCallBack: null
    };

    if (AutoInit) {
        Me.Init();
    }

    return _tiposComp;
}
