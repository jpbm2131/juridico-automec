const FileManagerControl = function (JSCore, $, Options, AutoInit = true) {

    const Defaults =
        {
            UploadPath: null,
            DownloadPath: null,
            DeleteEndpoint: null,

            SeletorID: '#DropZone',
            PermiteMultiplos: true,
            AutoProcessar: true,
            UploadConcluidoCallBack: null,
            DeleteCallBack: null,
            AdicionadoCallBack: null,

            TabelaDownloads: null
        }


    const Opts = $.extend(Defaults, Options);


    let _DropZone;
    let _DeleteCallBack = Opts.DeleteCallBack;
    let _AdicionadoCallBack = Opts.AdicionadoCallBack;
    let _UploadConcluidoCallBack = Opts.UploadConcluidoCallBack;

    const _Uploads = [];
    const _$DzContainer = $(Opts.SeletorID);

    const Me = {
        Init: () => {

            if (_$DzContainer.length === 0) {
                console.warn(`O seletor passado para o dropzone '${Opts.SeletorID}' não corresponde a um elemento do DOM`);
                return;
            }


            Me.InitDropZone();
            Me.BindEvents();

        },
        BindEvents: () => {
            $('.dz-btn-add', _$DzContainer).on('click', () => {
                _$DzContainer.click();
            });

            if (Opts.TabelaDownloads) {
                $('.action-button', Opts.TabelaDownloads).on('click', Me.OnActionButtonClick);
            }

        },
        InitDropZone: () => {


            _DropZone = new window.Dropzone(Opts.SeletorID, {
                url: Opts.UploadPath,
                autoProcessQueue: Opts.AutoProcessar,
                paramName: 'arquivo',
                allowMultiple: Opts.PermiteMultiplos,
                maxFilesize: 10, // MB
                previewTemplate: window.Templates.ObterDropZoneTemplate(),
                headers: {
                    'authorization': 'token ' + JSCore.API.Token
                },
                init: function () {

                    var myDropzone = this;

                    this.on('removedfile', function () {

                        if (this.files.length === 0) {
                            $('.dz-message', _$DzContainer).show();
                        }


                    });
                    this.on('addedfile', function (file) {

                        if (this.files.length > 1 && !Opts.PermiteMultiplos) {
                            this.removeFile(this.files[0]);
                        }


                        if (_AdicionadoCallBack && typeof _AdicionadoCallBack == 'function') {
                            const RetAdd = _AdicionadoCallBack(file);
                            if (RetAdd === false) {
                                this.removeFile(this.files[0]);
                                return;
                            }
                        }

                        if (!file.type.match(/image.*/)) {
                            const r = /(.+?)\/?((\w+)\.(\w+))?$/;

                            let Ext = file.name.replace(r, '$4');
                            if (Ext.length === 0) {
                                Ext = 'bin';
                            }
                            myDropzone.emit('thumbnail', file, `/assets/css/icons/FileIcons/${Ext}.svg`);
                            $('.js-dz-remove-link', file.previewElement).on('click',
                                () => {
                                    Me.RemoverArquivo(file);
                                });
                        }

                        file.previewElement.Lock = JSCore.Lock(file.previewElement, 'Enviando Arquivo...', true, '32');
                        file.container = $('.dz-message', _$DzContainer).hide();

                        if (_AdicionadoCallBack && typeof _AdicionadoCallBack == 'function') {
                            _AdicionadoCallBack(file);
                        }

                    });
                    this.on('uploadprogress', function (file, progress, bytesSent) {
                        $('.progresso-upload', file.previewElement).css('width', progress + '%');
                        if (progress === 100) {
                            setTimeout(() => {
                                $('.progresso-upload', file.previewElement).css('width', 0);
                            }, 500);
                        }
                    });
                    this.on('success', (file, response) => {
                        $('.js-dz-remove-link', file.previewElement).removeClass('d-none');
                        _Uploads.push(response.data);
                        file.registroID = response.data.registroID;

                        if (_UploadConcluidoCallBack && typeof _UploadConcluidoCallBack == 'function') {
                            _UploadConcluidoCallBack(file, response);
                        }
                    });
                    this.on('complete', function () {

                        const file = arguments[0];
                        if (file.previewElement.Lock) file.previewElement.Lock.UnLock();
                        $('.js-file-row', file.removeClass).removeClass('opacity-50');

                    });
                    this.on('error', function (file, response) {
                        console.log('Erro', arguments);

                        if (_UploadConcluidoCallBack && typeof _UploadConcluidoCallBack == 'function') {
                            _UploadConcluidoCallBack(file, response);
                        }
                    });
                    this.on('confirm(', function () {

                        console.log('confirm', arguments);

                    });

                }
            });
        },
        ObterUploads: () => {
            return _Uploads;
        },
        RemoverArquivo: (file) => {

            const EndPoint = JSCore.API.MapEndPoint(1, '/juridico/arquivo/' + file.registroID);

            JSCore.API.Delete(EndPoint,
                JSCore.API.Token,
                null,
                () => {
                    return file;
                },
                (sucesso, dados, ExData) => {

                    //$Btn.get(0).Spin.stop();
                    console.log(ExData);

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Não foi possível excluir o arquivo.');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    _Uploads.RemoveItem((x) => {
                        return (file.registroID === x.registroID);
                    });

                    _DropZone.removeFile(ExData);

                });


        },
        Disable: () => {
            _$DzContainer.addClass('dz-disabled');
        },
        Enable: () => {
            _$DzContainer.removeClass('dz-disabled');
        },
        OnActionButtonClick: (e) => {

            const Action = e.currentTarget.dataset.action;

            switch (Action) {

                case 'download':
                    Me.EfetuarDownload(e);
                    break;
                case 'delete':
                    Me.ProcessarDelete(e);
                    break;
            }


        },
        ProcessarDelete: (e) => {

            if (!_DeleteCallBack) {
                console.warn('Não há nenhum callback associado com a propriedade DeleteCallBack do controle FileManager');
                return;
            }

            if (typeof (_DeleteCallBack) !== 'function') {
                console.warn('O objeto associado à propriedade DeleteCallback do controle Filemanager deve ser uma funcion');
                return;
            }

            const $TR = Me.ObterTRDoElemento(e.currentTarget);
            if ($TR.length === 0) return;


            const Arquivo = Me.ObterArquivoDaTR($TR);
            if (!Arquivo) return;


            JSCore.Popup.Confirm(`Deseja realmente excluir o arquivo:<br> <strong>${Arquivo.nome}</strong>.`,
                (confirma, RetData) => {

                    if (!confirma) {
                        RetData.$TR.removeClass('d-none');
                        return;
                    }

                    _DeleteCallBack(Arquivo, (Sucesso) => {

                        if (Sucesso === undefined || Sucesso === null) {
                            console.warn('a função de callback de delete não retornou um valor válido. Deve retornar um booleano com o sucesso da operação');
                            RetData.$TR.removeClass('d-none');
                            return;
                        }

                        if (Sucesso) {
                            RetData.$TR.remove();
                        } else {
                            RetData.$TR.removeClass('d-none');
                        }

                    });

                },
                'Excluir Arquivo',
                {
                    $TR: $TR,
                    Arquivo: Arquivo
                }, 1,
                {width: '100%'});

            $TR.addClass('d-none');

        },
        ObterArquivoDaTR: ($TR) => {


            const $TDOperador = $('.js-file-operador', $TR);
            return {
                nome: $('.js-file-nome', $TR).text(),
                operador: {
                    operadorID: parseInt($TDOperador[0].dataset.operadorId),
                    nome: $TDOperador.text()
                },
                tamanho: $TR[0].dataset.tamanho,
                registroID: parseInt($TR[0].dataset.registroId)
            }

        },
        ObterTRDoElemento: (ElementoRef) => {

            return $(ElementoRef).closest('tr');
        },
        EfetuarDownload: (e) => {

            const $TR = Me.ObterTRDoElemento(e.currentTarget);
            if ($TR.length === 0) return;


            const Arquivo = Me.ObterArquivoDaTR($TR);
            if (!Arquivo) return;

            var DownloadEndpoint = null;

            if (typeof Opts.DownloadPath == 'function') {
                DownloadEndpoint = Opts.DownloadPath(Arquivo);
            } else {
                DownloadEndpoint = Opts.DownloadPath ?? `/juridico/download/${Arquivo.registroID}`;
            }

            var EndPoint = JSCore.API.MapEndPoint(1, DownloadEndpoint);

            JSCore.API.Get(EndPoint,
                JSCore.API.Token,
                () => {
                    return Arquivo.nome
                },
                (sucesso, dados, ExData) => {

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    const blob = new Blob([dados], {type: dados.type || 'application/octet-stream'});
                    var filename = ExData;

                    const blobURL = window.URL.createObjectURL(blob);
                    const tempLink = document.createElement('a');
                    tempLink.style.display = 'none';
                    tempLink.href = blobURL;
                    tempLink.setAttribute('download', filename);

                    if (typeof tempLink.download === 'undefined') {
                        tempLink.setAttribute('target', '_blank');
                    }

                    document.body.appendChild(tempLink);
                    tempLink.click();
                    document.body.removeChild(tempLink);

                    setTimeout(() => {
                        // Para Firefox é necessario um delay para revogar o objeto de Url
                        window.URL.revokeObjectURL(blobURL);
                    }, 100);

                });


        },
        ProcessarFila: () => {
            _DropZone.processQueue();
        },
        LimparFila: () => {
            _DropZone.removeAllFiles()
        }
    };


    // Retorno de Objeto

    const _FileManager = {
        Init: Me.Init,
        ObterUploads: Me.ObterUploads,
        Disable: Me.Disable,
        Enable: Me.Enable,
        ProcessarFila: Me.ProcessarFila,
        Limpar: Me.LimparFila
    };

    Object.defineProperties(_FileManager,
        {
            'DeleteCallBack': {
                get: () => {
                    return _DeleteCallBack;
                },
                set: (value) => {
                    _DeleteCallBack = value;
                }
            },
            'AdicionadoCallBack': {
                get: () => {
                    return _AdicionadoCallBack;
                },
                set: (value) => {
                    _AdicionadoCallBack = value;
                }
            },
            'UploadConcluidoCallBack': {
                get: () => {
                    return _UploadConcluidoCallBack;
                },
                set: (value) => {
                    _UploadConcluidoCallBack = value;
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

    return _FileManager;
}