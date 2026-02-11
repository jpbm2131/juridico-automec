const PedidosCompControl = function (JSCore, $, AutoInit = true) {


    const _$Container = $('.c-pedidos');
    const _Templates = window.Templates.Juridico.Componentes.Pedidos;
    let _TimerResetValidacao;

    const Me = {
        Init: () => {

            Me.BindEvents();

        },
        BindEvents: () => {


            $('.action-button', _$Container).on('click', Me.OnActionButtonClick);
            $('#txtPedido').on('keyup', Me.OnTxtAddKeyUp);

        },
        OnActionButtonClick: (e) => {


            switch (e.currentTarget.dataset.action.toLowerCase()) {
                case 'confirm':
                    Me.AdicionarPedido();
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
        AdicionarPedido: () => {

            const $InputNome = $('#txtPedido');
            const $Container = $InputNome.closest('.js-pedidos-form');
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


            Me.AdicionarPedidoNoGrid({
                registroID: 0,
                pedido: $InputNome.val()
            });

            _TimerResetValidacao = setTimeout(() => {
                Validador.Limpar($Container);
                _TimerResetValidacao = null;
            }, 1000);


            $InputNome.val('');

        },
        AdicionarPedidoNoGrid: (Pedido) => {

            const $Row = $(_Templates.ObterPedidoGridRow(Pedido));
            $('.js-pedidos-grid tbody', _$Container).append($Row);

            $('.js-action-button', $Row).on('click', Me.OnActionButtonClick);

        },
        Editar: function ($TR) {

            Me.SetUIEditMode($TR, true);

        },
        SetUIEditMode: ($TR, ModoEdicao, ConfirmarEdicao = false) => {

            Me.TrocarTDPedido($TR, ModoEdicao, ConfirmarEdicao);
            Me.TrocarActionButtns($TR, ModoEdicao);

        },
        TrocarTDPedido: ($TR, ModoEdicao, ConfirmarEdicao) => {

            const $TD = $('.js-td-pedido', $TR);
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
        CancelarEdicao: ($TR) => {

            Me.SetUIEditMode($TR, false);

        },
        ConfirmarEdicao: ($TR) => {

            const $Input = $('.js-td-pedido input');
            if ($Input.val().superTrim().length === 0) {
                $Input[0].focus();
                return;
            }
            Me.SetUIEditMode($TR, false, true);
        },
        Excluir: ($TR) => {

            $TR.remove();

        },
        OnInputEditKeyUp: (e) => {

            if (e.keyCode === 27 || e.which === 27) {
                Me.CancelarEdicao($(e.currentTarget).closest('tr'));
            }

            if (e.keyCode === 13 || e.which === 13) {
                Me.ConfirmarEdicao($(e.currentTarget).closest('tr'));
            }

        },
        OnTxtAddKeyUp: (e) => {

            if (e.keyCode === 13 || e.which === 13) {
                Me.AdicionarPedido();
            }


            if (e.keyCode === 27 || e.which === 27) {
                e.currentTarget.value = '';
            }
        },
        ObterPedidos: () => {

            const Ret = [];
            const $TRs = $('.js-pedidos-grid tbody tr', _$Container);

            $TRs.each((i, o) => {

                Ret.push({

                    registroid: parseInt(o.dataset.registroId),
                    pedido: $('.js-td-pedido span', o).text()

                });

            });

            return Ret;

        }
    };

    // Retorno de Objeto

    const _PedidoComp = {
        Init: Me.Init,
        ObterPedidos: Me.ObterPedidos
    };


    if (AutoInit) {
        Me.Init();
    }

    return _PedidoComp;
}