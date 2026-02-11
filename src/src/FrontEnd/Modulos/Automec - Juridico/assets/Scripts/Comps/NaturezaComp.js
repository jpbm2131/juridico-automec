const NaturezaCompControl = function (JSCore, $, AutoInit = true) {

    let _TXTAddNome;
    let _Alterado = false;
    let _$ModalContainer;
    const _Templates = window.Templates.Juridico.Componentes.NaturezaJuridica;

    if (!$.fn.TagColorPicker) {
        console.warn('É necessário incorporar o componente TagColorPicker');
    }

    let _Modal;

    const Me = {
        Init: () => {

            Me.BindEvents();
        },
        BindEvents: () => {

            $('.js-btn-natureza').on('click', Me.AbrirModal);

        },
        BindModalEvents: ($Container) => {

            JSCore.Utils.LaddaBind($Container);
            $('.js-tag-color-select', $Container).TagColorPicker({
                onChange: Me.OnCorTagAlterada,
                exibirSomentePaleta: true
            });

            $('.js-btn-add-nj').on('click', Me.AdicionarNaturezaJuridica);
        },
        AbrirModal: (e) => {

            JSCore.Utils.LaddaStop(e);

            const $ModalContents = $(_Templates.ObterModalNatureza());
            //const $ModalContents = $($('#ModalNatureza').html());
            _$ModalContainer = $ModalContents;

            _Modal = JSCore.Popup.Modal.Show(
                $ModalContents,
                'Gerenciar Naturezas',
                false,
                () => {
                    _TXTAddNome = $('#txtAddNJNome')[0];
                    Me.CarregarNaturezas();
                    Me.BindModalEvents(_$ModalContainer);

                    $('.js-add-tag-color-select').TagColorPicker().RandomizeColor();
                    _Alterado = false;
                },
                null,
                () => {
                    if (_NaturezaComp.SyncCallBack && typeof (_NaturezaComp.SyncCallBack) === 'function') {
                        _NaturezaComp.SyncCallBack(_Alterado, Me.ObterNaturezasDoGrid());
                    }
                }
            );

        },
        BindGridEvents: () => {

            const $Grid = $('#NatJurGrid');
            $('.js-tag-color-select', $Grid).TagColorPicker({
                onChange: Me.OnCorTagAlterada,
                exibirSomentePaleta: true
            });

            $('.action-button', $Grid).on('click', Me.onActionButtonClick);
        },
        OnCorTagAlterada: (el, bgCor, foreCor) => {

            if ($(el).hasClass('js-add-tag-color-select')) return;

            const $TR = $(el).closest('.js-grid-tr');
            Me.SalvarNatureza($TR, Me.ObterNaturezaDaTR($TR));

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
                    Me.ExcluirNatureza($TR);
                    break;
            }
        },
        CarregarNaturezas() {

            const EndPoint = JSCore.API.MapEndPoint(1, '/juridico/naturezasjurica');

            JSCore.API.Get(EndPoint,
                JSCore.API.Token,
                () => {
                    return JSCore.Lock('.js-grid');
                },
                (sucesso, dados, exData) => {

                    exData.UnLock();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados),
                            'Não foi possível obter as naturezas de processo.');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    Me.MontarGrid(dados.data);

                    Me.ToggleEmpty(dados.data.length === 0);

                });

        },
        MontarGrid: (NatJurs) => {

            NatJurs.forEach((o) => {
                Me.AdicionarGridRow(o);
            });

            Me.BindGridEvents();
        },
        AdicionarGridRow: (NatJur) => {

            const $Row = $(_Templates.ObterNaturezaGridRow(NatJur));
            $('#NatJurGrid>tbody').append($Row);

            return $Row;

        },
        ObterNaturezaDaTR: ($TR) => {

            const ColorComp = $('.js-tag-color-select', $TR)[0];

            const $Input = $('.td-natureza input', $TR);
            var Texto = ($Input.length > 0) ? $Input.val() : $('.js-nj-nome', $TR).text();

            return {
                registroID: parseInt($TR.get(0).dataset.registroId),
                nome: Texto,
                tagBgColor: ColorComp.dataset.tagBgColor,
                tagFgColor: ColorComp.dataset.tagFgColor
            }

        },
        SalvarNatureza: ($TR, NaturezaJuridica) => {

            const EndPoint = JSCore.API.MapEndPoint(1, `/juridico/naturezajurica/${NaturezaJuridica.registroID}`);

            JSCore.API.PutJson(EndPoint,
                JSCore.API.Token,
                NaturezaJuridica,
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

                    $('.td-natureza input').val(dados.data.nome);
                    Me.FecharEdicao(exData.$TR, true);
                    _Alterado = true;
                });

        },
        EditarRow: ($TR) => {


            const $TD = $TR.children('.td-natureza');
            const $Span = $('.js-nj-nome', $TD);

            const Input = document.createElement('input');
            Input.setAttribute('type', 'text');
            Input.setAttribute('value', $Span.text());
            Input.classList.add('js-nj-edit-input');
            Input.classList.add('form-control');
            Input.classList.add('d-none');

            $TD.append(Input);

            $('.js-nj-nome', $TD).addClass('d-none');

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
                Me.SalvarNatureza($TR, Me.ObterNaturezaDaTR($TR));
                return;
            }


            if (KeyCode === 27) {
                const $TR = $(e.currentTarget).closest('.js-grid-tr');
                Me.FecharEdicao($TR, false);
            }

        },
        FecharEdicao: ($TR, Confirmar) => {

            const $TD = $TR.children('.td-natureza');
            const $Input = $('input', $TD);
            const $Span = $('.js-nj-nome', $TD);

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

            const $TD = $TR.children('.td-natureza');
            const $Input = $('input', $TD);

            if ($Input.length === 0) return;

            if ($Input.val().length === 0) {
                $Input[0].focus();
                return;
            }


            Me.SalvarNatureza($TR, Me.ObterNaturezaDaTR($TR));


        },
        ExcluirNatureza: ($TR) => {


            JSCore.Popup.Confirm(
                'Deseja realmente excluir esta natureza jurídica?<br><br>Todos os processos que utilizam essa natureza jurídica ficarão sem referência.',
                (Sucesso, ExData) => {
                    if (Sucesso) { Me.ProcessarExclusao(ExData); }
                },
                'Excluir Natureza Jurídica',
                $TR,
                1);

        },
        ProcessarExclusao: ($TR) => {

            const NaturezaID = Me.ObterNaturezaDaTR($TR).registroID;

            const EndPoint = JSCore.API.MapEndPoint(1, `/juridico/naturezajurica/${NaturezaID}`);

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

            $('#EmptyNatJur').toggleClass('d-none', !Show);
            $('#NatJurGrid').toggleClass('d-none', Show).parent().toggleClass('centralize', Show).toggleClass('align-items-start', !Show);

        },
        AdicionarNaturezaJuridica: (e) => {


            if (_TXTAddNome.value.superTrim().length === 0) {
                setTimeout(() => {
                    $('.js-btn-add-nj')[0].spin.stop();
                }, 100);
                return;
            }

            const ColorComp = $('.js-add-tag-color-select')[0];

            const EndPoint = JSCore.API.MapEndPoint(1, '/juridico/naturezajurica');

            const Natureza = {
                nome: _TXTAddNome.value,
                tagBgColor: ColorComp.dataset.tagBgColor,
                tagFgColor: ColorComp.dataset.tagFgColor
            }

            JSCore.API.PostJson(EndPoint,
                JSCore.API.Token,
                Natureza,
                () => {
                    ColorComp.setAttribute('style', 'pointer-events: none;');
                    _TXTAddNome.disabled = true;
                },
                (sucesso, dados) => {

                    $('.js-btn-add-nj')[0].spin.stop();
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
        ObterNaturezasDoGrid: () => {

            const TRs = $('#NatJurGrid tr').get();
            if (TRs.length === 0) return [];

            const Ret = [];

            TRs.forEach(x => {
                Ret.push(Me.ObterNaturezaDaTR($(x)));
            });

            return Ret;

        }
    }

    // Retorno de Objeto

    const _NaturezaComp = {
        Init: Me.Init,
        SyncCallBack: null
    };

    if (AutoInit) {
        Me.Init();
    }

    return _NaturezaComp;
}
