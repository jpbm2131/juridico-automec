const PartesCompControl = function (JSCore, $, AutoInit = true) {

    const POLO_ATIVO_STR = 'Polo Ativo';
    const POLO_PASSIVO_STR = 'Polo Passivo';

    const _$Container = $('.c-partes');
    let _TimerResetValidacao;

    const _Templates = window.Templates.Juridico.Componentes.Partes;

    const Me = {
        Init: () => {

            Me.BindEvents();

        },
        BindEvents: () => {

            $('.action-button', _$Container).on('click', Me.OnActionButtonClick);


        },
        OnActionButtonClick: (e) => {


            switch (e.currentTarget.dataset.action.toLowerCase()) {
                case 'confirm':
                    Me.AdicionarParte();
                    break;
                case 'edit':
                    Me.Editar($(e.currentTarget).closest('tr'));
                    break;
                case 'cancel':
                    Me.CancelarEdicao($(e.currentTarget).closest('tr'));
                    break;
                case 'confirm-edit':
                    Me.ConfirmarEdicao($(e.currentTarget).closest('tr'));
                    break;
                case 'delete':
                    Me.Excluir($(e.currentTarget).closest('tr'));
                    break;

            }

        },
        AdicionarParte: () => {

            const $InputNome = $('#txtPartes');
            const $Container = $InputNome.closest('.js-partes-form');
            if (!Validador.Validar($Container)) {

                if (_TimerResetValidacao) {
                    clearTimeout(_TimerResetValidacao);
                }

                _TimerResetValidacao = setTimeout(() => {
                    Validador.Limpar($Container);
                    _TimerResetValidacao = null;
                }, 2000);

                $InputNome[0].focus();
                return;
            }


            Me.AdicionarParteNoGrid({
                registroID: 0,
                nome: $InputNome.val(),
                poloAtivo: $('#chkPoloAtivo').is(':checked')
            });

            _TimerResetValidacao = setTimeout(() => {
                Validador.Limpar($Container);
                _TimerResetValidacao = null;
            }, 1000);


            $InputNome.val('');
            $('#chkPoloAtivo')[0].checked = false;

        },
        AdicionarParteNoGrid: (Parte) => {

            const $Row = $(_Templates.ObterParteGridRow(Parte, POLO_ATIVO_STR, POLO_PASSIVO_STR));
            $('.js-table-polo-grid tbody', _$Container).append($Row);

            $('.js-action-button', $Row).on('click', Me.OnActionButtonClick);

        },
        Editar: function ($TR) {

            Me.SetUIEditMode($TR, true);

        },
        SetUIEditMode: ($TR, ModoEdicao, ConfirmarEdicao = false) => {

            Me.TrocarTDNome($TR, ModoEdicao, ConfirmarEdicao);
            Me.TrocarTDPolo($TR, ModoEdicao, ConfirmarEdicao);
            Me.TrocarActionButtns($TR, ModoEdicao);

        },
        TrocarTDNome: ($TR, ModoEdicao, ConfirmarEdicao) => {

            const $TD = $('.js-td-nome', $TR);
            const $Span = $('span', $TD);

            if (ModoEdicao) {
                $Span.addClass('d-none');
                const Input = document.createElement('input');
                Input.classList.add('form-control');
                Input.classList.add('form-control-sm');
                Input.setAttribute('type', 'text');
                Input.value = $Span.text();
                $TD.append(Input);
                Input.focus();

                Input.addEventListener('keyup', Me.OnInputEditKeyUp);
            } else {

                const $Input = $('input', $TD);
                if (ConfirmarEdicao) {
                    $Span.text($Input.val());
                }
                $Input.remove();
                $Span.removeClass('d-none');
            }

        },
        TrocarTDPolo: ($TR, ModoEdicao, ConfirmarEdicao) => {

            const $TD = $('.js-td-polo', $TR);
            const $Span = $('span', $TD);

            if (ModoEdicao) {
                $Span.addClass('d-none');
                $TD.append(_Templates.ObterSwitchPoloEdit($Span.text() === POLO_ATIVO_STR));

            } else {

                const $HtmlContent = $('.js-polo-content', $TD);

                if (ConfirmarEdicao) {
                    const EhPoloAtivo = $('input', $HtmlContent).is(':checked');
                    $Span.text((EhPoloAtivo) ? 'Polo Ativo' : 'Polo Passivo');
                    $HtmlContent.closest('.js-td-polo')[0].dataset.poloAtivo = EhPoloAtivo ? '1' : '0';
                }

                $HtmlContent.remove();
                $Span.removeClass('d-none');
            }

        },
        TrocarActionButtns: ($TR, ModoEdicao) => {

            if (ModoEdicao) {
                $('.js-act-edit', $TR)
                    .removeClass('fa-pencil js-act-edit')
                    .addClass('fa-check text-success js-act-confirm-edit')
                    .attr('title', 'Confirmar')[0]
                    .dataset.action = 'confirm-edit';

                $('.js-act-delete', $TR)
                    .removeClass('fa-trash js-act-delete')
                    .addClass('fa-cancel js-act-cancel')
                    .attr('title', 'Cancelar')[0]
                    .dataset.action = 'cancel';

            } else {

                $('.js-act-confirm-edit', $TR)
                    .removeClass('fa-check js-act-confirm text-success')
                    .addClass('fa-pencil js-act-edit')
                    .attr('title', 'Editar')[0]
                    .dataset.action = 'edit';

                $('.js-act-cancel', $TR)
                    .removeClass('fa-cancel js-act-cancel')
                    .addClass('fa-trash js-act-delete')
                    .attr('title', 'Excluir')[0]
                    .dataset.action = 'delete';
            }

        },
        OnInputEditKeyUp: (e) => {

            if (e.keyCode === 27 || e.which === 27) {
                Me.CancelarEdicao($(e.currentTarget).closest('tr'));
            }

        },
        CancelarEdicao: ($TR) => {

            Me.SetUIEditMode($TR, false);

        },
        ConfirmarEdicao: ($TR) => {

            const $Input = $('.js-td-nome input');
            if ($Input.val().superTrim().length === 0) {
                $Input[0].focus();
                return;
            }
            Me.SetUIEditMode($TR, false, true);
        },
        Excluir: ($TR) => {

            $TR.remove();

        },
        ObterPartes: () => {

            const Ret = [];
            const $TRs = $('.js-table-polo-grid tbody tr', _$Container);

            $TRs.each((i, o) => {

                Ret.push({

                    registroid: parseInt(o.dataset.registroId),
                    nome: $('.js-td-nome span', o).text(),
                    poloPassivo: ($('.js-td-polo', o)[0].dataset.poloAtivo === '1')

                });

            });

            return Ret;
        }
    };

    // Retorno de Objeto

    const _PartesComp = {
        Init: Me.Init,
        ObterPartes: Me.ObterPartes
    };

    Object.defineProperties(_PartesComp,
        {
            'QuantPartes': {
                get: () => {
                    return $('.js-table-polo-grid tbody tr', _$Container).length;
                }
            },
            'ContemPartesContrarias': {
                get: () => {
                    return Me.ObterPartes().filter(x => x.poloPassivo).length >= 1 &&
                        Me.ObterPartes().filter(x => !x.poloPassivo).length >= 1;
                }
            }
        });

    if (AutoInit) {
        Me.Init();

    }

    return _PartesComp;
}