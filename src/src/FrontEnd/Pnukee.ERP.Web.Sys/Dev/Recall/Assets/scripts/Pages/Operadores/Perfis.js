const PerfisControl = function (JSCore, $, AutoInit = true) {

    //ENUMS
    let ENUM_State = {};

    (function (Enum) {
        Enum[Enum['IDLE'] = 0] = 'IDLE';
        Enum[Enum['CARREGANDO'] = 1] = 'CARREGANDO';

    })(ENUM_State);

    const _Template = Templates.Recall.Operadores.Perfis;

    let _$BtnBtnSalvarPerfil;
    let _CurrentModal;


    const Me = {
        Init: () => {
            Me.BindEvents();
            Me.SelecionarAdmin();
            this.State = ENUM_State.IDLE;
        },
        BindEvents: () => {
            $('#BtnAddPerfil').on('click', Me.OnAddNewClick);

            $('#GridPerfis tr').on('click', Me.OnGridPerfisClick);
            $('#GridPerfis .action-button').on('click', Me.OnActionButtonClick);

            $('#GridPermissoes .perm-switch>input').on('change', Me.OnPermissaoAlterada);


            JSCore.Utils.MonitorarEnterEscape($('#GridPerfis input[type="text"]'), Me.SalvarPerfil, Me.CancelarEdicaoPerfil);
        },
        OnAddNewClick: () => {


            _CurrentModal = JSCore.Popup.Modal.Show(_Template.ModalNovoPerfil(),
                'Criar Perfil',
                false,
                () => {
                    _$BtnBtnSalvarPerfil = $('#btnSalvarPerfil');
                    JSCore.Utils.LaddaBind('.modal-novo-perfil');
                    $('#txtPerfilNome').on('keyup', Me.OnPerfilNomeKeyUp);
                    _$BtnBtnSalvarPerfil.on('click', Me.SalvarPerfil);
                },
                null,
                null,
                () => { });

        },
        OnPerfilNomeKeyUp: (e) => {
            _$BtnBtnSalvarPerfil.toggleClass('disabled', e.currentTarget.value.length === 0);
        },
        SalvarPerfil: (e) => {


            let EndPoint;
            let Metodo;
            let Nome;
            let Editando;
            let Botao = null;

            if ($(e.currentTarget).closest('#GridPerfis').length === 0) {

                EndPoint = JSCore.API.MapEndPoint(1, '/recall/acesso/perfildeoperador');
                Metodo = JSCore.API.PostJson;
                Nome = $('#txtPerfilNome').val();
                Editando = false;
                Botao = e.currentTarget;

            } else {

                const $TR = $(e.currentTarget).closest('tr');
                const PerfilID = $TR[0].dataset.registroId;

                EndPoint = JSCore.API.MapEndPoint(1, `/recall/acesso/perfildeoperador/${PerfilID}`);
                Metodo = JSCore.API.PatchJson;
                Nome = $('input[type="text"]', $TR).val();
                Editando = true;
            }

            Metodo(EndPoint,
                JSCore.API.Token,
                {
                    nome: Nome
                },
                () => {
                    return {
                        Btn: Botao,
                        Modal: _CurrentModal,
                        Editando: Editando
                    }
                },
                (sucesso, dados, exData) => {

                    if (exData.Btn) {
                        exData.Btn.spin.stop();
                    }

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    if (exData.Modal) {
                        exData.Modal.Close();
                    }

                    if (exData.Editando) {
                        Me.ConcluirEdicao(dados.data);
                    } else {
                        Me.ExibirPerfil(dados.data);
                    }
                });

        },
        OnGridPerfisClick: (e) => {

            if ($(e.currentTarget).hasClass('js-selected')) return;

            this.State = ENUM_State.CARREGANDO;

            const TR = e.currentTarget;
            const $TR = $(TR);
            $('#GridPerfis tr').removeClass('selected js-selected');

            $TR.addClass('selected js-selected');
            Me.SelecionarPermissoes($('input[type="hidden"]', TR).val().split(','));

            Me.BloquearAdmin(TR.dataset.admin === '1');

            this.State = ENUM_State.IDLE;

        },
        SelecionarPermissoes: (Permissoes) => {

            $(`#GridPermissoes input[type="checkbox"]`).prop('checked', false);

            Permissoes.forEach(x => {
                $(`#GridPermissoes input[value="${x}"]`).prop('checked', true);
            });

        },
        BloquearAdmin: (AplicarBloqueio) => {
            $(`#GridPermissoes input`).prop('disabled', AplicarBloqueio);
        },
        OnPermissaoAlterada: (e) => {

            if (this.State === ENUM_State.CARREGANDO) return;

            const Permissao = e.currentTarget.value;
            const Habilitada = e.currentTarget.checked;

            const PerfilID = Me.ObterCurrentPerfilID();

            const EndPoint = JSCore.API.MapEndPoint(1, `/recall/acesso/perfildeoperador/${PerfilID}/permissao`);

            JSCore.API.PatchJson(EndPoint,
                JSCore.API.Token,
                {
                    Permissao: Permissao,
                    habilidada: Habilitada
                },
                () => {
                    return PerfilID;
                },
                (sucesso, dados, PerfilID) => {


                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    $(`#GridPerfis tr[data-registro-id="${PerfilID}"] input[type="hidden"]`).val(dados.data.permissoes.join());

                });
        },
        ObterCurrentPerfilID: () => {
            const $TR = $('#GridPerfis tr.selected');
            if ($TR.length === 0) return 0;
            return parseInt($TR[0].dataset.registroId);
        },
        SelecionarAdmin: () => {

            $('#GridPerfis tr.js-tr-admin').click();

        },
        OnActionButtonClick: (e) => {

            switch (e.currentTarget.dataset.action.toLowerCase()) {
                case 'edit':
                    Me.IniciarEdicaoPerfil($(e.currentTarget).closest('tr'));
                    break;
                case 'delete':
                    Me.ConfirmarExclusao(e);
                    break;
                case 'confirm':
                    Me.SalvarPerfil(e);
                    break;
                case 'cancel':
                    Me.CancelarEdicaoPerfile(e);
                    break;
            }

        },
        IniciarEdicaoPerfil: ($TR) => {

            Me.SetPerfilEditModeUI($TR, true);


        },
        SetPerfilEditModeUI: ($TR, InEditMode) => {

            const $TD = $('.js-perfil-nome', $TR);
            const $Span = $('span', $TD);
            const $Input = $('input[type="text"]', $TD);


            $Span.toggleClass('d-none', InEditMode);
            $Input.toggleClass('d-none', !InEditMode);

            $('.js-act-edit', $TR).toggleClass('d-none', InEditMode);
            $('.js-act-editing', $TR).toggleClass('d-none', !InEditMode);

            if (InEditMode) {
                $Input[0].dataset.currentData = $Input.val();
                $Input[0].focus();
                $Input[0].select();
            }
        },
        CancelarEdicaoPerfil: (e) => {

            const $TR = $(e.currentTarget).closest('tr');
            Me.SetPerfilEditModeUI($TR, false);
        },
        ConcluirEdicao: (Perfil) => {

            const $TR = $(`#GridPerfis tr[data-registro-id="${Perfil.registroID}"]`);
            const $TD = $('.js-perfil-nome', $TR);
            const $Span = $('span', $TD);

            $Span.text(Perfil.nome);

            Me.SetPerfilEditModeUI($TR, false);

        },
        ExibirPerfil: (Perfil) => {

            const $TR = $(_Template.NovoPerfil(Perfil));
            $('#GridPerfis tbody').append($TR);


            $($TR).on('click', Me.OnGridPerfisClick);
            $('.action-button', $TR).on('click', Me.OnActionButtonClick);

            $TR.click();
        },
        ConfirmarExclusao: (e) => {

            const $TR = $(e.currentTarget).closest('tr');

            const Perfil = {
                nome: $('.js-perfil-nome > span', $TR).text(),
                perfilID: parseInt($TR[0].dataset.registroId)
            }
            JSCore.Popup.Confirm(_Template.ConfirmarExclusao(Perfil), (sucesso, exData) => {
                if (!sucesso) return;
                Me.ExcluirPerfil(exData);
            }, 'Excluir Perfil', Perfil, 1);

        },
        ExcluirPerfil: (PerfilData) => {

            const EndPoint = JSCore.API.MapEndPoint(1, `/recall/acesso/perfildeoperador/${PerfilData.perfilID}`);

            JSCore.API.Delete(
                EndPoint,
                JSCore.API.Token,
                null,
                () => { },
                (sucesso, dados) => {

                    //$Btn.get(0).Spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    const $TR = $(`#GridPerfis tr[data-registro-id="${dados.data.registroID}"]`);
                    $TR.remove();
                    Me.SelecionarAdmin();

                });

        }
    };

    // Retorno de Objeto

    const _Perfis = {
        Init: Me.Init
    };

    Object.defineProperties(_Perfis,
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

    if (AutoInit) {
        Me.Init();
    }

    return _Perfis;
}
export default PerfisControl;