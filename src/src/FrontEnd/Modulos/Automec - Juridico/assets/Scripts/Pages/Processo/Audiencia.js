const AudienciaControl = function (JSCore, $, AutoInit = true) {


    const _$Container = $('.c-audiencias');
    let _TimerResetValidacao;

    const _Templates = window.Templates.Juridico.Processos;

    const Me = {
        Init: () => {

            Me.BindEvents();

        },
        BindEvents: () => {
            $('.action-button', _$Container).on('click', Me.OnActionButtonClick);
            $('input', '.js-audiencia-form').on('keyup', Me.OnFormInputEditKeyUp);

        },
        OnActionButtonClick: (e) => {

            switch (e.currentTarget.dataset.action.toLowerCase()) {
                case 'confirm':
                    Me.AdicionarAudiencia();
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
        AdicionarAudiencia: () => {

            const $InputData = $('#txtData');
            const $Container = $InputData.closest('.js-audiencia-form');

            if (!Validador.Validar($Container)) {

                if (_TimerResetValidacao) {
                    clearTimeout(_TimerResetValidacao);
                }

                _TimerResetValidacao = setTimeout(() => {
                    Validador.Limpar($Container);
                    _TimerResetValidacao = null;
                }, 2000);
                $InputData.parent().addClass('col-8');
                $InputData[0].focus();
                return;
            }


            const TimeCampos = $('#txtHora')[0].value.split(':');
            const Data = Me.ToDate($InputData.val());

            Data.setHours(parseInt(TimeCampos[0]));
            Data.setMinutes(parseInt(TimeCampos[1]));


            Me.AdicionarAudienciaNoGrid({
                registroID: 0,
                data: Data
            });

            _TimerResetValidacao = setTimeout(() => {
                Validador.Limpar($Container);
                _TimerResetValidacao = null;
            }, 1000);


            $InputData.val('');
            $('#txtHora').val('');

        },
        AdicionarAudienciaNoGrid: (Audiencia) => {

            const $Row = $(_Templates.ObterAudienciaGridRow(Audiencia));
            $('.js-audiencias-grid tbody', _$Container).append($Row);

            $('.js-action-button', $Row).on('click', Me.OnActionButtonClick);

        },
        Editar: function ($TR) {

            Me.SetUIEditMode($TR, true);

        },
        SetUIEditMode: ($TR, ModoEdicao, ConfirmarEdicao = false) => {

            Me.TrocarTDData($TR, ModoEdicao, ConfirmarEdicao);
            Me.TrocarTDHora($TR, ModoEdicao, ConfirmarEdicao);
            Me.TrocarActionButtns($TR, ModoEdicao);

        },
        TrocarTDData: ($TR, ModoEdicao, ConfirmarEdicao) => {

            const $TD = $('.js-td-data', $TR);
            const $Span = $('span', $TD);

            if (ModoEdicao) {

                const Data = Me.ToDate($Span.text());
                $Span.addClass('d-none');
                const Input = document.createElement('input');
                Input.classList.add('form-control');
                Input.classList.add('form-control-sm');
                Input.setAttribute('type', 'date');
                Input.value = Data.getFullYear() + '-' + (Data.getMonth() + 1).toString().padStart(2, '0') + '-' + Data.getDate().toString().padStart(2, '0');
                Input.dataset.lastDate = Input.value;

                $TD.append(Input);
                Input.focus();

                Input.addEventListener('keyup', Me.OnInputEditKeyUp);
                Input.addEventListener('change', Me.OnDataChange);

            } else {

                const $Input = $('input', $TD);
                if (ConfirmarEdicao) {
                    const Data = Me.ToDate($Span.text());
                    $Span.text(Data.toLocaleDateString('pt-BR'));
                }
                $Input.remove();
                $Span.removeClass('d-none');
            }

        },
        TrocarTDHora: ($TR, ModoEdicao, ConfirmarEdicao) => {

            const $TD = $('.js-td-hora', $TR);
            const $Span = $('span', $TD);

            if (ModoEdicao) {

                $Span.addClass('d-none');
                const Input = document.createElement('input');
                Input.classList.add('form-control');
                Input.classList.add('form-control-sm');
                Input.setAttribute('type', 'time');

                $(Input).attr('required', true);
                JSCore.Masks.Hora(Input);

                Input.value = $Span.text();


                $TD.append(Input);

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
            } if (e.keyCode === 13 || e.which === 13) {

                const $TR = $(e.currentTarget).closest('tr');

                if (e.currentTarget.type === 'date') {
                    $('.js-td-hora input', $TR)[0].focus();
                } else {
                    $('.js-act-confirm-edit', $TR).click();
                }

            }

        },
        CancelarEdicao: ($TR) => {

            Me.SetUIEditMode($TR, false);

        },
        ConfirmarEdicao: ($TR) => {

            const $Input = $('.js-td-data input');
            if ($Input.val().superTrim().length === 0) {
                $Input[0].focus();
                return;
            }
            Me.SetUIEditMode($TR, false, true);
        },
        Excluir: ($TR) => {

            $TR.remove();

        },
        ObterAudiencias: () => {

            const Ret = [];
            const $TRs = $('.js-audiencias-grid tbody tr', _$Container);

            $TRs.each((i, o) => {


                const Data = Me.ToDate($('.js-td-data', o).text());

                Ret.push({
                    registroid: parseInt(o.dataset.registroId),
                    data: Data,
                    hora: $('.js-td-hora', o)[0].innerText
                });

            });

            return Ret;
        },
        ToDate: (sData) => {

            if (!sData) return null;

            if (sData.indexOf('/') > 0) {

                const DtFlds = sData.split('/');
                if (DtFlds.length !== 3) return null;
                return new Date(DtFlds[2], parseInt(DtFlds[1]) - 1, DtFlds[0]);

            } else {
                const DtFlds = sData.split('-');
                if (DtFlds.length !== 3) return null;
                return new Date(DtFlds[0], parseInt(DtFlds[1]) - 1, DtFlds[2]);
            }
        },
        OnDataChange: (e) => {
            if (!e.currentTarget.value) {
                e.currentTarget.value = e.currentTarget.dataset.lastDate;
            }
        },
        OnFormInputEditKeyUp: (e) => {

            if (e.keyCode === 13 || e.which === 13) {

                if (e.currentTarget.type === 'date') {
                    $('#txtHora')[0].focus();
                } else {
                    const $TR = $(e.currentTarget).closest('.js-audiencia-form');
                    if ($('#txtData').val()) {
                        if (e.currentTarget.value) {
                            $('.js-act-confirm', $TR).click();
                        }
                    } else {
                        $('#txtData')[0].focus();
                    }

                }

            }
        }
    };

    // Retorno de Objeto

    const _Audiencia = {
        Init: Me.Init,
        ObterAudiencias: Me.ObterAudiencias
    };

    if (AutoInit) {
        Me.Init();
    }

    return _Audiencia;
}