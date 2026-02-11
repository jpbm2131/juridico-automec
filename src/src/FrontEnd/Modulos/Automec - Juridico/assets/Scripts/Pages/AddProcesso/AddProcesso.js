const AddProcessoControl = function (JSCore, $, AutoInit = true) {

    const _Componentes = {};
    const Me = {
        Init: () => {

            //setTimeout(() => {
            //    myUndefinedFunction();
            //}, 5000);
            //window.Recorder.start();
            Me.InicializarComponentes();
            Me.BindEvents();
            Me.MaskItens();

        },
        BindEvents: () => {

            _Componentes.NaturezaMgr.SyncCallBack = (Alterado, Naturezas) => { Me.SyncCombo(Alterado, '#cmbNaturezas', Naturezas); }
            _Componentes.UnidadesMgr.SyncCallBack = (Alterado, Unidades) => { Me.SyncCombo(Alterado, '#cmbUnidades,#cmbUnidades2', Unidades); }
            _Componentes.ProbabilidadeMgr.SyncCallBack = (Alterado, Probabilidades) => { Me.SyncCombo(Alterado, '#cmbProbabilidades', Probabilidades); }
            _Componentes.StatusMgr.SyncCallBack = (Alterado, Statues) => { Me.SyncCombo(Alterado, '#cmbStatus', Statues); }
            _Componentes.TiposMgr.SyncCallBack = (Alterado, Tipos) => { Me.SyncCombo(Alterado, '#cmbTipos', Tipos); }
            _Componentes.ResultadoMgr.SyncCallBack = (Alterado, Resultados) => { Me.SyncCombo(Alterado, '#cmbResultados', Resultados); }

            $('#BtnAddProc').on('click', Me.SalvarProcesso);
            $('#txtProcesso').on('keypress', Me.OnTxtProcessoKeyPress).on('focusout', Me.ChecarDuplicidade);
        },
        ChecarDuplicidade: (e) => {


            if (!e.currentTarget.value || e.currentTarget.value.trim().length === 0) {
                return;
            }

            if (e.currentTarget.dataset.ultimaPesquisa && e.currentTarget.dataset.ultimaPesquisa === e.currentTarget.value) {
                return;
            }

            const EndPoint = JSCore.API.MapEndPoint(1, `/juridico/processo/checarduplicidade?Numero=${encodeURIComponent(e.currentTarget.value)}`);

            JSCore.API.Get(EndPoint,
                JSCore.API.Token,
                () => {
                    return {
                        ctrl: e.currentTarget,
                        value: e.currentTarget.value
                    }
                },
                (sucesso, dados, exData) => {

                    if (!sucesso) {
                        JSCore.Log.RequestErro(dados);
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    exData.ctrl.dataset.ultimaPesquisa = exData.value;

                    if (dados.payload.data.existe) {
                        const $Fdbk = $(document.createElement("div"));
                        $Fdbk.addClass("js-validacao-feedback validacao-feedback invalid-feedback");
                        $Fdbk.text('Processo duplicado');
                        $(exData.ctrl).addClass('is-invalid').after($Fdbk);
                        JSCore.Popup.Toast.Alerta('Já existe um processo cadastrado com esse número.',
                            'Processo existente',
                            { timeout: 2500 });
                    } else {
                        $(exData.ctrl).removeClass('is-invalid').next().remove();
                    }
                });

        },
        MaskItens: function () {

            JSCore.Masks.Moeda('#txtValorDaCausa');
            JSCore.Masks.Hora('#txtHora');

        },
        SyncCombo: (Alterado, ComboSelector, Data) => {

            if (!Alterado) return;

            const Opts = Data.map((x) => { return new Option(x.nome, x.registroID, false, false); });

            const curSelectedVal = $(ComboSelector).val();

            const OptSel = Opts.find(x => x.value === curSelectedVal);
            if (OptSel) {
                OptSel.selected = true;
            } else {
                Opts.unshift(new Option('', '', true, true));
            }

            $(ComboSelector).empty();
            $(ComboSelector).append(Opts).trigger('change');


        },
        InicializarComponentes: () => {

            const UploadPath = JSCore.API.MapEndPoint(1, '/juridico/arquivo');

            _Componentes.NaturezaMgr = new NaturezaCompControl(JSCore, $);
            _Componentes.PartesMgr = new PartesCompControl(JSCore, $);
            _Componentes.PedidosMgr = new PedidosCompControl(JSCore, $);
            _Componentes.UnidadesMgr = new UnidadesCompControl(JSCore, $);
            _Componentes.ProbabilidadeMgr = new ProbabilidadeCompControl(JSCore, $);
            _Componentes.StatusMgr = new StatusCompControl(JSCore, $);
            _Componentes.TiposMgr = new TiposCompControl(JSCore, $);
            _Componentes.ResultadoMgr = new ResultadoCompControl(JSCore, $);
            _Componentes.FileManager = new FileManagerControl(JSCore, $,
                {
                    UploadPath: UploadPath
                });

        },
        SalvarProcesso: (e) => {


            if (!Me.ValidarPreSalva()) {
                JSCore.Utils.LaddaStop(e);
                return;
            }

            const Processo = Me.ObterProcessoDoForm();
            const EndPoint = JSCore.API.MapEndPoint(1, '/juridico/processo');

            JSCore.API.PostJson(EndPoint,
                JSCore.API.Token,
                Processo,
                () => {
                    _Componentes.FileManager.Disable();
                },
                (sucesso, dados) => {

                    _Componentes.FileManager.Enable();
                    $('#BtnAddProc').get(0).spin.stop();

                    if (!sucesso) {
                        JSCore.Log.RequestErro(dados);
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    const Redirect = $('#chkRedirect').is(':checked');

                    if (!Redirect) {
                        window.localStorage.setItem('toast',
                            JSON.stringify({ tipo: 'success', mensagem: 'O processo foi cadastrado corretamente.' }));
                        window.location = `/juridico/processo/${dados.data.registroID}`;
                    } else {
                        JSCore.Popup.Toast.Sucesso('O processo foi cadastrado corretamente.');
                        setTimeout(() => { window.location.reload() }, 1500);

                    }
                });

        },
        ValidarPreSalva: () => {

            $('#txtPartes, #txtPedido').prop('required', false);
            $('#txtData, #txtHora').prop('required', ($('#txtData').val().length > 0 || $('#txtHora').val().length > 0));

            if (!Validador.Validar('#vForm')) {
                $('#txtPartes, #txtPedido').attr('required', true);
                return false;
            }

            if (_Componentes.PartesMgr.QuantPartes < 2) {
                JSCore.Popup.Toast.Alerta('É necessário informar as partes do processo', 'Partes Requeridas');
                return false;
            }

            if (!_Componentes.PartesMgr.ContemPartesContrarias) {
                JSCore.Popup.Toast.Alerta('O processo precisa ter partes contrárias', 'Partes Requeridas');
                return false;
            }


            return true;
        },
        ObterProcessoDoForm: () => {

            let Audiencia = null;

            if ($('#txtData').val().length > 0 && $('#txtHora').val().length > 0) {
                Audiencia = {
                    data: Me.ToDate($('#txtData').val()),
                    hora: $('#txtHora').val()
                }
            };

            return {
                numero: $('#txtProcesso').val(),
                naturezaID: JSCore.Utils.ToIntOu($('#cmbNaturezas').val(), 0),
                partes: _Componentes.PartesMgr.ObterPartes(),
                pedidos: _Componentes.PedidosMgr.ObterPedidos(),
                unidadeID: JSCore.Utils.ToIntOu($('#cmbUnidades').val(), 0),
                unidade2ID: JSCore.Utils.ToIntOu($('#cmbUnidades2').val(), 0),
                departamento: $('#txtDepartamento').val(),
                funcaoExercida: $('#txtFuncaoExercida').val(),
                gerente: $('#txtGerente').val(),
                valorDaCausa: JSCore.Utils.ToNum($('#txtValorDaCausa').val()),
                motivos: $('#txtMotivos').val(),
                comarca: $('#txtComarca').val(),
                vara: $('#txtVara').val(),
                audiencia: Audiencia,
                probabilidadeID: JSCore.Utils.ToIntOu($('#cmbProbabilidades').val(), 0),
                statusid: JSCore.Utils.ToIntOu($('#cmbStatus').val(), 0),
                tipoid: JSCore.Utils.ToIntOu($('#cmbTipos').val(), 0),
                resultadoProcessualID: JSCore.Utils.ToIntOu($('#cmbResultados').val(), 0),
                arquivosCodes: _Componentes.FileManager.ObterUploads().map(x => x.arquivoCode, []),
                andamento: $('#txtAndamento').val()
            }

        },
        OnTxtProcessoKeyPress: (e) => {

            if (!(/[0-9]|\./.test(e.originalEvent.key))) {
                e.preventDefault();
                return false;
            }

            return true;
        },
        ToDate: (sData) => {

            if (!sData) return null;
            const DtFlds = sData.split('-');
            if (DtFlds.length !== 3) return null;

            return new Date(DtFlds[0], parseInt(DtFlds[1]) - 1, DtFlds[2]);
        }
    };

    // Retorno de Objeto

    const _AddProcesso = {
        Init: Me.Init
    };

    Object.defineProperty(_AddProcesso,
        'Componentes',
        {
            get: () => _Componentes
        });

    if (AutoInit) {
        Me.Init();
    }

    return _AddProcesso;
}
JSCore.Pronto((JSCore, $) => {

    window.AddProcesso = new AddProcessoControl(JSCore, $);
    window.Sentry.configureScope(scope => scope.setTransactionName('Adicionar Processo'));


});