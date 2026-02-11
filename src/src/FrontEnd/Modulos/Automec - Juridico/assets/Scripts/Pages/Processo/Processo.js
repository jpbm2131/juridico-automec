const ProcessoControl = function (JSCore, $, ProcessoID, AutoInit = true) {

    const _Componentes = {};
    const Me = {
        Init: () => {

            Me.ShowCrossPageToast();
            Me.InicializarComponentes();
            Me.BindEvents();
            Me.MaskItens();


        },
        BindEvents: () => {

            _Componentes.NaturezaMgr.SyncCallBack = (Alterado, Naturezas) => { Me.SyncCombo(Alterado, '#cmbNaturezas', Naturezas); }
            _Componentes.UnidadesMgr.SyncCallBack = (Alterado, Unidades) => { Me.SyncCombo(Alterado, '#cmbUnidades,#cmbUnidades2', Unidades); }
            _Componentes.ProbabilidadeMgr.SyncCallBack = (Alterado, Probabilidades) => { Me.SyncCombo(Alterado, '#cmbProbabilidades', Probabilidades); }
            _Componentes.ResultadoMgr.SyncCallBack = (Alterado, Resultados) => { Me.SyncCombo(Alterado, '#cmbResultados', Resultados); }
            _Componentes.StatusMgr.SyncCallBack = (Alterado, Statues) => { Me.SyncCombo(Alterado, '#cmbStatus', Statues); }
            _Componentes.TiposMgr.SyncCallBack = (Alterado, Tipos) => { Me.SyncCombo(Alterado, '#cmbTipos', Tipos); }

            $('#BtnSaveProc').on('click', Me.SalvarProcesso);
            $('#txtProcesso').on('keypress', Me.OnTxtProcessoKeyPress);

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

            const UploadPath = JSCore.API.MapEndPoint(1, `/juridico/processo/${ProcessoID}/arquivo`);

            _Componentes.NaturezaMgr = new NaturezaCompControl(JSCore, $);
            _Componentes.PartesMgr = new PartesCompControl(JSCore, $);
            _Componentes.PedidosMgr = new PedidosCompControl(JSCore, $);
            _Componentes.UnidadesMgr = new UnidadesCompControl(JSCore, $);
            _Componentes.ProbabilidadeMgr = new ProbabilidadeCompControl(JSCore, $);
            _Componentes.ResultadoMgr = new ResultadoCompControl(JSCore, $);
            _Componentes.StatusMgr = new StatusCompControl(JSCore, $);
            _Componentes.TiposMgr = new TiposCompControl(JSCore, $);
            _Componentes.FileManager = new FileManagerControl(JSCore, $,
                {
                    UploadPath: UploadPath,
                    DeleteCallBack: Me.OnDeleteArquivo,
                    TabelaDownloads: '#tblDownloads'
                });
            _Componentes.AudienciasMgr = new AudienciaControl(JSCore, $);

        },
        SalvarProcesso: (e) => {


            if (!Me.ValidarPreSalva()) {
                JSCore.Utils.LaddaStop(e);
                return;
            }

            const Processo = Me.ObterProcessoDoForm();

            const EndPoint = JSCore.API.MapEndPoint(1, `/juridico/processo/${ProcessoID}`);

            JSCore.API.PutJson(EndPoint,
                JSCore.API.Token,
                Processo,
                () => {
                    _Componentes.FileManager.Disable();
                },
                (sucesso, dados) => {

                    _Componentes.FileManager.Enable();

                    $('#BtnSaveProc').get(0).spin.stop();

                    if (!sucesso) {
                        JSCore.Log.RequestErro(dados);
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    JSCore.Popup.Toast.Sucesso('O processo foi alterado corretamente.', 'Processo Alterado', { timeout: 1500 });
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



            return {
                numero: $('#txtProcesso').val(),
                naturezaID: isNaN($('#cmbNaturezas').val()) ? 0 : parseInt($('#cmbNaturezas').val()),
                partes: _Componentes.PartesMgr.ObterPartes(),
                pedidos: _Componentes.PedidosMgr.ObterPedidos(),
                unidadeID: isNaN($('#cmbUnidades').val()) ? 0 : parseInt($('#cmbUnidades').val()),
                unidade2ID: isNaN($('#cmbUnidades2').val()) ? 0 : parseInt($('#cmbUnidades2').val()),
                departamento: $('#txtDepartamento').val(),
                funcaoExercida: $('#txtFuncaoExercida').val(),
                gerente: $('#txtGerente').val(),
                valorDaCausa: JSCore.Utils.ToNum($('#txtValorDaCausa').val()),
                motivos: $('#txtMotivos').val(),
                comarca: $('#txtComarca').val(),
                vara: $('#txtVara').val(),
                audiencias: _Componentes.AudienciasMgr.ObterAudiencias(),
                probabilidadeID: isNaN($('#cmbProbabilidades').val()) ? 0 : parseInt($('#cmbProbabilidades').val()),
                statusid: isNaN($('#cmbStatus').val()) ? 0 : parseInt($('#cmbStatus').val()),
                tipoid: isNaN($('#cmbTipos').val()) ? 0 : parseInt($('#cmbTipos').val()),
                resultadoProcessualID: isNaN($('#cmbResultados').val()) ? 0 : parseInt($('#cmbResultados').val()),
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
        },
        OnDeleteArquivo: (Arquivo, ResultCallBack) => {

            const EndPoint = JSCore.API.MapEndPoint(1, `/juridico/arquivo/${Arquivo.registroID}`);

            JSCore.API.Delete(EndPoint,
                JSCore.API.Token,
                null,
                () => {
                    return ResultCallBack;
                },
                (sucesso, dados, ResultCallBack) => {


                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        ResultCallBack(false);
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    ResultCallBack(dados.sucesso);
                });
        },
        ShowCrossPageToast: () => {

            const Toast = window.localStorage.getItem('toast');
            if (!Toast) {
                return;
            }

            const ToastData = JSON.parse(Toast);

            switch (ToastData.tipo) {
                case 'success':
                    JSCore.Popup.Toast.Sucesso(ToastData.mensagem);
                    break;
            }
        }


    };

    // Retorno de Objeto

    const _ProcessoCnt = {
        Init: Me.Init
    };

    Object.defineProperty(_ProcessoCnt,
        'Componentes',
        {
            get: () => _Componentes
        });

    if (AutoInit) {
        Me.Init();
    }

    return _ProcessoCnt;
}
JSCore.Pronto((JSCore, $) => {

    window.ProcessoControl = new ProcessoControl(JSCore, $, window.PageInfo.ProcessoID);
    window.Sentry.configureScope(scope => scope.setTransactionName('Juridico - Edição Processo'));


});