/*jshint esversion: 6 */
import PerfisControl from './Perfis.js';
import GridOperadoresControl from './GridOperadores.js';
import LicControl from './Lic.js';

const OperadoresControl = function (JSCore, $, AutoInit = true) {

    //xTask: Cadastrar Operador
    //xTask: Editar Operador
    //xTask: Controlar Licenciamento
    //xTask: Resetar Senha
    //Task: Deletar Operador
    //xTask: Desconectar Operador
    //xTask: Exibir ultimo acesso do operador

    //ENUMS
    const ENUM_State = {};

    (function (Enum) {
        Enum[Enum['IDLE'] = 0] = 'IDLE';
        Enum[Enum['CARREGANDO'] = 1] = 'CARREGANDO';
        Enum[Enum['EDITANDO'] = 2] = 'EDITANDO';
        Enum[Enum['CRIANDO'] = 3] = 'CRIANDO';
        Enum[Enum['SALVANDO'] = 4] = 'SALVANDO';

    })(ENUM_State);

    const _$TabOperadores = $('#TabOperadores');

    let _CurrentLocker;

    const _Controles = {};

    const Me = {
        //#region Inicialização
        Init: () => {

            Me.Status = ENUM_State.IDLE;
            Me.SetStatus(ENUM_State.IDLE);
            Me.InitControles();
            Me.BindEvents();
            Me.SelecionarOperadorAtual();

            if (PageInfo && PageInfo.licenciamento) {
                if (PageInfo.licenciamento.disponiveis <= 0) {
                    Me.OnLicencasIndisponiveis()
                }
            }

        },
        BindEvents: () => {
            $('.js-cmd-item').on('click', Me.OnCmdClick);
            $('#cmbOperadorPermissoesSel').on('change', Me.AplicarPerfil);
            $('#BtnCancelar').on('click', Me.OnBtnCancelarClick);
            $('#btnSalvar').on('click', Me.onBtnSalvarClick);
            $(_Controles.GridOperadores).on('operador_alterado', Me.OnOperadorAlterado);
            $(_Controles.Lic).on('licmax', Me.OnLicencasIndisponiveis);
            $(_Controles.Lic).on('licdisponivel', Me.OnLicencasDisponiveis);
        },
        InitControles: function () {
            _Controles.PerfisControl = new PerfisControl(JSCore, $);
            _Controles.GridOperadores = new GridOperadoresControl(JSCore, $);
            _Controles.Lic = new LicControl(JSCore, $);
        },
        //#endregion
        //#region Handlers
        OnCmdClick: (e) => {
            switch (e.currentTarget.dataset.action.toLowerCase()) {
                case 'adicionar-novo':
                    Me.SetStatus(ENUM_State.CRIANDO);
                    break;
                case 'ver-ultimo-acesso':
                    Me.ExibirUltimoAcessoDoOperador(_Controles.GridOperadores.CurOperador);
                    break;
                case 'desconectar':
                    Me.DesconectarOperador(_Controles.GridOperadores.CurOperador);
                    break;
                case 'reset-pwd':
                    Me.ResetarSenha(_Controles.GridOperadores.CurOperador);
                    break;
                case 'delete-operador':
                    //TODO: Implementar Exclusão do operador
                    break;

            }
        },
        OnOperadorAlterado: (e) => {
            Me.ExibirOperador(e.operador);
        },
        OnLicencasIndisponiveis: () => {
            $('.js-cmd-item[data-action="adicionar-novo"]').addClass('disabled-novo');
        },
        OnLicencasDisponiveis: () => {
            $('.js-cmd-item[data-action="adicionar-novo"]').removeClass('disabled-novo');
        },
        //#endregion
        //#region UI
        SetStatus: (Status) => {

            console.info('Alterando status de -> para: ', ENUM_State[Me.GetStatus()], ENUM_State[Status]);

            Me.Status = Status;
            Me.AtualizarUIPeloStatus();

        },
        GetStatus: () => {
            return Me.Status;
        },
        AtualizarUIPeloStatus: () => {

            const Status = Me.GetStatus();

            $('.js-cmd-item', _$TabOperadores).toggleClass('disabled', Status !== ENUM_State.EDITANDO);

            if (Status !== ENUM_State.CARREGANDO && Status !== ENUM_State.SALVANDO) {
                if (_CurrentLocker) {
                    _CurrentLocker.UnLock();
                    _CurrentLocker = null;
                }
            }

            switch (Status) {
                case ENUM_State.EDITANDO:
                    $('#AbaPerfis, #CardOperadoresSideBar').removeClass('disabled');
                    $('#BtnCancelar').addClass('d-none');
                    break;
                case ENUM_State.CRIANDO:
                    Me.SetUIParaCriar();
                    break;
                case ENUM_State.CARREGANDO:
                    _CurrentLocker = JSCore.Utils.Lock('.content');
                    break;
                case ENUM_State.IDLE:
                    break;
                case ENUM_State.SALVANDO:
                    _CurrentLocker = JSCore.Utils.Lock('.content', 'Salvando, Aguarde');
                    break;
            }

        },
        SetUIParaCriar: () => {

            $('#GridOperadores .selected').removeClass('selected');
            $('.js-cmd-item', _$TabOperadores).addClass('disabled');

            const Switch = $('#chkBloqueado')[0].switch;
            Switch.enable();
            Switch.uncheck();
            $('#cmbOperadorPermissoesSel')[0].selectedIndex = 0;

            $(`#GridPermissoesOperador1 input[type="checkbox"]`).prop('checked', false);
            $(`#GridPermissoesOperador2 input[type="checkbox"]`).prop('checked', false);

            //Desabilita a guia de perfis e sidebar
            $('#AbaPerfis, #CardOperadoresSideBar').addClass('disabled');
            $('#BtnCancelar').removeClass('d-none');

            window.Validador.Limpar('#vForm');

            delete $('#txtEmail')[0].dataset.validatorIgnorarId;

            $('#vForm input[type="text"]').val('')[0].focus();


        },
        //#endregion
        //#region Exibição
        SelecionarOperadorAtual: () => {
            const CurrOperadorID = window.FrontConfigs.Sessao.Operador.RegistroID;
            $('#CardOperadoresSideBar').removeClass('disabled');
            $(`#GridOperadores tr[data-registro-id="${CurrOperadorID}"] > td`).first().click();
        },
        ExibirOperador: (Operador) => {

            const DB = new window.DataBinder('#vForm');
            DB.FormBind(Operador);

            Me.SetStatus(ENUM_State.EDITANDO);

            if (Operador.perfilAssociado && Operador.perfilAssociado.registroID > 0) {
                JSCore.Combos.SelectID('#cmbOperadorPermissoesSel', Operador.perfilAssociado.registroID)
            } else {
                const $Cmb = $('#cmbOperadorPermissoesSel');
                if (Operador.admin) {
                    $Cmb[0].selectedIndex = 1;
                } else {
                    $Cmb[0].selectedIndex = 0;
                }
                $Cmb.trigger('change');
            }

            //Bloqueia a Auto-Edição / Operação
            if (parseInt(Operador.registroID) === window.FrontConfigs.Sessao.Operador.RegistroID) {
                $('.js-cmd-item', _$TabOperadores).not('[data-action="adicionar-novo"]').addClass('disabled');
                $('#chkBloqueado')[0].switch.disable();
            } else {
                $('#chkBloqueado')[0].switch.enable();
            }

            const txtEmail = $('#txtEmail')[0];
            txtEmail.dataset.validatorIgnorarId = Operador.registroID;
            txtEmail.dataset.currentEmail = Operador.email;

            $(`#GridPermissoesOperador1 input[type="checkbox"]`).prop('checked', false);
            $(`#GridPermissoesOperador2 input[type="checkbox"]`).prop('checked', false);

            const Permissoes = Operador.permissoes;
            Permissoes.forEach(x => {
                $(`#GridPermissoesOperador1 input[value="${x}"]`).prop('checked', true);
            });

            const Proibicoes = Operador.proibicoes;
            Proibicoes.forEach(x => {
                $(`#GridPermissoesOperador2 input[value="${x}"]`).prop('checked', true);
            });


        },
        CarregarDadosDoOperador: (OperadorID) => {
            Me.SetStatus(ENUM_State.EDITANDO.CARREGANDO);
        },
        AplicarPerfil: (e) => {

            $(`#GridPermissoesOperador1 input[type="checkbox"]`).prop('checked', false);

            const PermissoesStr = JSCore.Combos.ObterOptionSelecionado(e.currentTarget).dataset.permissoes;
            let Bloqueado;

            if (PermissoesStr) {

                const Permissoes = PermissoesStr.split(',');

                Permissoes.forEach(x => {
                    $(`#GridPermissoesOperador1 input[value="${x}"]`).prop('checked', true);
                });

                Bloqueado = true;

            } else {
                Bloqueado = false;
            }

            $(`#GridPermissoesOperador1 input`).prop('disabled', Bloqueado);
        },
        //#endregion
        //#region Salvamentos
        onBtnSalvarClick: (e) => {
            setTimeout(() => {
                Me.SalvarOperador(e);
            }, 150);

        },
        SalvarOperador: (e) => {

            if (!window.Validador.Validar('#vForm')) {
                JSCore.Utils.LaddaStop(e);
                return;
            }

            if (Me.GetStatus() === ENUM_State.CRIANDO) {
                Me.SalvarNovoOperador(e);
                return;
            }

            Me.SalvarEdicaoDoOperador(e);

        },
        SalvarEdicaoDoOperador: () => {

            const Operador = Me.ObterOperadorDoForm(_Controles.GridOperadores.CurOperador);

            if (Operador.email.toLowerCase() !== $('#txtEmail')[0].dataset.currentEmail.toLowerCase()) {
                JSCore.Popup.Confirm(`O e-mail do operador foi alterado<br>Essa alteração fará com que as credenciais de acesso sejam redefinidas<br>Deseja realmente alterar o e-mail do operador?`, (Confirmado, ExData) => {
                    if (!Confirmado) {
                        $('#btnSalvar')[0].spin.stop();
                        return
                    }

                    const TxtEmail = $('#txtEmail')[0];
                    TxtEmail.dataset.currentEmail = TxtEmail.value.toLowerCase();
                    Me.SalvarOperador();

                }, `Perca de Credenciais`, null, 1);
                return;
            }

            const EndPoint = JSCore.API.MapEndPoint(1, `/recall/acesso/${Operador.registroID}`);

            JSCore.API.PutJson(EndPoint,
                JSCore.API.Token,
                Operador,
                () => {
                },
                (sucesso, dados) => {

                    $('#btnSalvar')[0].spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }
                    _Controles.GridOperadores.AtualizarOperador(dados.data);
                    JSCore.Popup.Toast.Sucesso('Alterações Efetuadas com sucesso.', null, {timeout: 1000});
                });

        },
        //#endregion
        //#region Criar Novo Operador
        OnBtnCancelarClick: () => {

            JSCore.Popup.Confirm('Deseja realmente cancelar o cadastro?', (confirmado) => {
                if (!confirmado) return;
                Me.SelecionarOperadorAtual();
            }, 'Cancelar', null, 1);

        },
        SalvarNovoOperador: (e) => {

            const Operador = Me.ObterOperadorDoForm({});

            const EndPoint = JSCore.API.MapEndPoint(1, '/recall/acesso/operador');
            JSCore.API.PostJson(EndPoint,
                JSCore.API.Token,
                Operador,
                () => {
                },
                (sucesso, dados) => {

                    $('#btnSalvar')[0].spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    Me.OnNovoOperadorAdicionado(dados.data);
                });
        },
        OnNovoOperadorAdicionado: (Operador) => {

            const Grid = _Controles.GridOperadores;
            Grid.AdicionarOperador(Operador);
            Me.SetStatus(ENUM_State.EDITANDO);
            Grid.Selecionar(Operador);
            _Controles.Lic.Incrementar();

        },
        //#endregion
        ExibirUltimoAcessoDoOperador: (Operador) => {

            if (!Operador) {
                console.warn('Solicitado ultima acesso de operador para um operador nulo.');
                return;
            }
            const EndPoint = JSCore.API.MapEndPoint(1, `/identidades/ultimoacesso/${Operador.registroID}`);

            JSCore.API.Get(EndPoint,
                JSCore.API.Token,
                () => {
                },
                (sucesso, dados) => {

                    const formatDate = (dateString) => {
                        const options = {
                            year: "numeric",
                            month: "long",
                            day: "numeric",
                            hour: "numeric",
                            minute: "numeric"
                        }
                        return new Date(dateString).toLocaleDateString('pt-br', options)
                    }
                    //$Btn[0].spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    if (!dados.data.ultimoAcesso) {
                        JSCore.Popup.Toast.Alerta(dados.data.textual, "Último acesso do operador");
                        return;
                    }

                    const UltimoAcesso = formatDate(dados.data.ultimoAcesso);
                    JSCore.Popup.Toast.Info(`Último acesso efetuado em: ${UltimoAcesso}<br>${dados.data.textual}`, "Último acesso do operador", {
                        timeout: 10000
                    });
                });
        },
        DesconectarOperador: (Operador) => {

            const EndPoint = JSCore.API.MapEndPoint(1, `/identidades/desconectar/${Operador.registroID}`);

            JSCore.API.Get(EndPoint,
                JSCore.API.Token,
                () => {
                    return Operador;
                },
                (sucesso, dados, ExData) => {

                    //$Btn[0].spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    JSCore.Popup.Toast.Sucesso(`O operador ${Operador.nome} foi desconectado`, null, {timeout: 1500});
                });

        },
        ResetarSenha: (Operador, IgnorarConfirmacao = false) => {

            if (!IgnorarConfirmacao) {
                JSCore.Popup.Confirm(`Deseja realmente redefinir a senha do operador ${Operador.nome}`, (Confirmado, ExData) => {
                    if (!Confirmado) return;
                    Me.ResetarSenha(ExData, true);
                }, `Redefinir senha do operador`, Operador, 1);
                return;
            }

            const EndPoint = JSCore.API.MapEndPoint(1, `/identidades/resetarsenha/${Operador.registroID}`);

            JSCore.API.PatchJson(EndPoint,
                JSCore.API.Token,
                null,
                () => {
                },
                (sucesso, dados) => {

                    //$Btn[0].spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    JSCore.Popup.Toast.Sucesso(`A senha do operador ${Operador.nome} foi redefinida`, null, {timeout: 1500});
                    JSCore.Popup.Toast.Info(`No próximo acesso utilize o e-mail como senha.`, null, {timeout: 0});

                });
        },

        ObterOperadorDoForm: (Operador) => {

            const DB = new window.DataBinder('#vForm');

            Operador = Operador || {};
            DB.ModelBind(Operador, true);

            const Permissoes = $('#GridPermissoesOperador1 input').toArray().map((x) => {

                if (x.checked) {
                    return x.value;
                }

                return null;

            }, []).filter(x => (!!x));
            const Proibicoes = $('#GridPermissoesOperador2 input').toArray().map((x) => {

                if (x.checked) {
                    return x.value;
                }

                return null;

            }, []).filter(x => (!!x));

            Operador.permissoes = Permissoes;
            Operador.proibicoes = Proibicoes;

            Operador.perfilID = (!Operador.perfilAssociado || isNaN(Operador.perfilAssociado.registroID)) ? 0 : parseInt(Operador.perfilAssociado.registroID);
            delete Operador.perfilAssociado;

            return Operador;
        }
    };

    // Retorno de Objeto

    const _Operadores = {
        Init: Me.Init
    };

    Object.defineProperties(_Operadores,
        {
            'Controles': {
                get: () => {
                    return _Controles;
                }
            },
            'Prop2': {
                get: () => {
                    return y;
                },
                set: (value) => {
                }
            }
        });

    if (AutoInit) {
        Me.Init();
    }

    return _Operadores;
}
JSCore.Pronto((JSCore, $) => {

    window.Operadores = new OperadoresControl(JSCore, $);

});