const CadastroControl = function (JSCore, $, AutoInit = true) {

    const _Componentes = {};
    let _EditorInsTecnicas;
    let _EditorInstConvocacao;

    const APIMediaEndpoint = JSCore.API.MapEndPoint(1, '/recall/arquivo');

    const Me = {
        Init: () => {

            Me.IniciarComponentes();
            Me.BindEvents();
            Me.InitCkEditors();
            Me.MaskItens();

        },
        BindEvents: () => {
            $('#btnSalvar').on('click', Me.Salvar);
        },
        MaskItens: () => {

            JSCore.Masks.Moeda('#txtValor');
            JSCore.Masks.Moeda('#txtBonus');

        },
        InitCkEditors: () => {


            window.ClassicEditor.create(document.querySelector('#txtInstrucoesTecnicas'), Me.ObterEditorConfigs()
            ).then(newEditor => {
                _EditorInsTecnicas = newEditor;
            }).catch(error => {
                console.error(error);
            });

            _EditorInstConvocacao = window.ClassicEditor.create(document.querySelector('#txtInstrucoesConvocacao'), Me.ObterEditorConfigs()
            ).then(newEditor => {
                _EditorInstConvocacao = newEditor;
            }).catch(error => {
                console.error(error);
            });
        },
        ObterEditorConfigs: () => {
            return {
                minHeight: '1000px',
                language: 'pt-br',
                extraPlugins: [Me.CKUploadAdapter],
                heading: {
                    options: [
                        {model: 'paragraph', title: 'Parágrafo', class: 'ck-heading_paragraph'},
                        {model: 'heading1', view: 'h1', title: 'Título 1', class: 'ck-heading_heading1'},
                        {model: 'heading2', view: 'h2', title: 'Título 2', class: 'ck-heading_heading2'},
                        {model: 'heading3', view: 'h3', title: 'Título 3', class: 'ck-heading_heading3'},
                        {model: 'heading4', view: 'h4', title: 'Título 4', class: 'ck-heading_heading4'},
                        {model: 'heading5', view: 'h5', title: 'Título 5', class: 'ck-heading_heading5'},
                        {model: 'heading6', view: 'h6', title: 'Título 6', class: 'ck-heading_heading6'}
                    ]
                },
                imageRemoveEvent: {
                    additionalElementTypes: null, // Adicione tipos adicionais de elemento para invocar eventos de retorno de chamada. O padrão é nulo e não é necessário. Já incluído ['imagem', 'imageblock', 'inlineImage']
                    // adicionalElementTypes: ['Image', 'ImageBlock', 'inLineImage'], // Demo para escrever tipos adicionais de elementos
                    callback: (imagesSrc, nodeObjects) => {

                        // NOTA: Imagem SRC é a matriz de SRC no objeto do nó é a matriz de NodeObject
                        // node object api: https://ckeditor.com/docs/ckeditor5/latest/api/module_engine_model_node-Node.html

                        //console.log('callback called', imagesSrc, nodeObjects);
                        //if (!imagesSrc[0].startsWith(window.FrontConfigs.APIUrl)) {
                        //    return;
                        //}
                        //imagesSrc.forEach((x) => {
                        //    x = x.split('/').at(-1);
                        //    Me.RemoverCodigoDeImagem(x);
                        //});


                    }
                }

            }
        },
        CKUploadAdapter: function (editor) {
            editor.plugins.get('FileRepository').createUploadAdapter = function (loader) {
                return new CK5UploadAdapter(loader,
                    APIMediaEndpoint + '?privado=false',
                    JSCore.API.Token,
                    'Arquivo');
            };
        },
        Salvar: (e) => {

            if (!Me.ValidacaoOk()) {
                JSCore.Utils.LaddaStop(e);
                return;
            }

            const RecallData = Me.ObterRecallDoForm();


            const EndPoint = JSCore.API.MapEndPoint(1, '/recall/admin/recall');

            JSCore.API.PostJson(EndPoint,
                JSCore.API.Token,
                RecallData,
                () => {
                    return e.currentTarget
                },
                (sucesso, dados, ExData) => {

                    JSCore.Utils.LaddaStop(ExData);

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    window.localStorage.setItem('toast', JSON.stringify({
                        tipo: 'success',
                        mensagem: 'O recall foi cadastrado corretamente.'
                    }));
                    window.location = `/recall/admin/recall/${dados.data.registroID}`;

                });

            console.log(RecallData);

        },
        RemoverCodigoDeImagem: (ImgCode) => {
            console.log('Remover ImgCode', ImgCode);
        },
        IniciarComponentes: () => {
            _Componentes.FileManager = new FileManagerControl(JSCore, $,
                {
                    UploadPath: APIMediaEndpoint
                });

        },
        ValidacaoOk: () => {

            if (!Validador.Validar('#vForm')) {
                document.querySelector('.content-inner').scrollTo(0, 0);
                return false;
            }

            const HtmlDescTecValida = Me.ValidarEditor(_EditorInsTecnicas.getData());
            const HtmlDescConvValida = Me.ValidarEditor(_EditorInstConvocacao.getData());


            if (!HtmlDescTecValida && !HtmlDescConvValida) {

                JSCore.Popup.Toast.Alerta('É necessário fornecer as instruções técnicas e instruções de convocações.', 'Campos obrigatórios');

                const Cords = $('#descconvocacao')[0].getBoundingClientRect();
                document.querySelector('.content-inner').scrollBy(0, Cords.top - 80);

                Me.DatacarEditor(_EditorInstConvocacao);
                Me.DatacarEditor(_EditorInsTecnicas);

                JSCore.Utils.ScrollTo('#descconvocacao');

                return false;

            }

            if (!HtmlDescTecValida) {

                JSCore.Popup.Toast.Alerta('É necessário fornecer as instruções técnicas do recall.', 'Campo obrigatório');


                JSCore.Utils.ScrollTo('#desctecnica');
                Me.DatacarEditor(_EditorInsTecnicas);

                return false;
            }

            if (!HtmlDescConvValida) {

                JSCore.Popup.Toast.Alerta('É necessário fornecer as instruções de convocações para o recall.', 'Campo obrigatório');
                const Cords = $('#descconvocacao')[0].getBoundingClientRect();
                document.querySelector('.content-inner').scrollBy(0, Cords.top - 80);

                JSCore.Utils.ScrollTo('#descconvocacao');
                Me.DatacarEditor(_EditorInstConvocacao);

                return false;
            }

            return true;


        },
        ValidarEditor: (HtmlEditor) => {


            if (!HtmlEditor || HtmlEditor.length === 0) {
                return false;
            }

            var Valido = HtmlEditor.replace(/(<([^>]+)>)/gi, '').replaceAll('&nbsp;', '').length > 0;
            if (!Valido) {

                const ContemImagem = /\<img(.+)?(src=\".+\")/.test(HtmlEditor);
                if (!ContemImagem) {
                    return false;
                }
            }

            return true;

        },
        ObterArquivosCodesDoEditor(HtmlEditor) {

            const EndPointRegex = APIMediaEndpoint.replace('https://', '').replaceAll('.', '\\.').replaceAll('/', '\\/');
            const RPattern = EndPointRegex + '[\\/]?([a-zA-Z1-9]+)';
            const regex = new RegExp(RPattern, 'gmi');
            regex.global = true;
            regex.ignoreCase = true;
            regex.multiline = true;

            const ImageCodes = [];
            let MatchItem;

            // const Matchs = regex.match(HtmlEditor);

            while ((MatchItem = regex.exec(HtmlEditor)) !== null) {

                if (MatchItem.index === regex.lastIndex) {
                    regex.lastIndex++;
                }

                ImageCodes.push(MatchItem[1]);
            }


            return ImageCodes;
        },
        DatacarEditor: (Editor) => {

            if (Editor.TimerDestaque) {
                clearInterval(Editor.TimerDestaque);
            }

            $(Editor.sourceElement).next().addClass('destaque');
            Editor.TimerDestaque = setTimeout(() => {
                    $(Editor.sourceElement).next().removeClass('destaque');
                },
                5000);

        },
        ObterRecallDoForm: () => {


            const Ret = {
                motivo: $('#txtMotivo').val(),
                codigo: $('#txtCodigo').val(),
                valor: JSCore.Utils.ToNum($('#txtValor').val()),
                bonus: JSCore.Utils.ToNum($('#txtBonus').val()),
                TipoID: JSCore.Utils.ToIntOu($('#cmbTipoRecall').val(), 0),
                instrucoesTecnicasHtml: _EditorInsTecnicas.getData(),
                instrucoesConvocacaoHtml: _EditorInstConvocacao.getData(),
                ativo: !($('#chkInativo').is(':checked')),
                dataInformativo: Me.ToDate($('#txtData').val())
            }

            const Obs = $('#txtObs').val();

            Ret.Observacoes = (Obs.length > 0) ? Obs : null;


            Ret.arquivosCodes = [].concat(
                Me.ObterArquivosCodesDoEditor(_EditorInsTecnicas.getData()),
                Me.ObterArquivosCodesDoEditor(_EditorInstConvocacao.getData()),
                _Componentes.FileManager.ObterUploads().map(x => x.arquivoCode, [])
            );


            return Ret;


        },
        ToDate: (sData) => {

            if (!sData) return null;
            const DtFlds = sData.split('-');
            if (DtFlds.length !== 3) return null;

            return new Date(DtFlds[0], parseInt(DtFlds[1]) - 1, DtFlds[2]);
        }
    };

    // Retorno de Objeto

    const _Cadastro = {
        Init: Me.Init
    };

    if (AutoInit) {
        Me.Init();
    }

    return _Cadastro;
}
JSCore.Pronto((JSCore, $) => {

    window.Cadastro = new CadastroControl(JSCore, $);
    window.Sentry.configureScope(scope => scope.setTransactionName('Adicionar Recall'));

});