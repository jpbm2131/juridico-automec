window.JSCore = (function ($) {


    const LogsParaManter = ['warn', 'error'];

    const ConsoleBuffer = [];
    const _IsDebugMode = window.DebugMode || false;


    function OffLog(LogsMantidos) {

        window.console = window.console || {};
        const Metodos = ['log', 'debug', 'warn', 'info', 'dir', 'dirxml', 'trace', 'profile'];
        Metodos.forEach((o) => {
            if (LogsMantidos.indexOf(o) === -1) {
                console[o] = function () {
                    ConsoleBuffer.push(arguments);
                };
            }
        });
    }

    if (_IsDebugMode) {
        console.warn('Debug Mode On');
    } else {
        OffLog(LogsParaManter);
    }

    function InDebugMode() {
        return window.DebugMode || _IsDebugMode;
    }

    //=========================================================
    //  INICIALIZAÇÃO
    //=========================================================
    const Inicializacao = (() => {

        const Me = {
            ReadyFnBuffer: null,
            Init: () => {
                $().ready(CallFuncs);
            }
        };

        Me.Pronto = (fn) => {

            if (fn !== undefined && typeof fn === 'function') {
                if (!Me.ReadyFnBuffer) {
                    Me.ReadyFnBuffer = fn;
                } else {
                    if (!Array.isArray(Me.ReadyFnBuffer)) {
                        const currfn = Me.ReadyFnBuffer;
                        Me.ReadyFnBuffer = [currfn];
                    }
                    Me.ReadyFnBuffer.push(fn);
                }

            } else {
                if (!fn) {
                    throw new Error('A inicialização do JSCore requer uma função como parâmetro que não pode ser nulo.');
                } else {
                    throw new Error('A inicialização do JSCore requer um tipo function como parâmetro.');
                }
            }

        };


        function CallFuncs() {

            console.info('Inicializando componentes');

            const funcsArray = Me.ReadyFnBuffer;

            if (!funcsArray) {
                return;
            }


            if (Array.isArray(funcsArray)) {
                funcsArray.forEach((fn) => {
                    fn(window.JSCore, window.$);
                });
            } else {
                funcsArray(window.JSCore, window.$);
            }

            console.info('Componentes Inicializados');

        }

        return Me;

    })();

    //=========================================================
    //  API
    //=========================================================
    const API = (() => {

        const Me = {
            MontarUrl: (versao, endPoint, Mock = false) => {


                let apiUrl = window.FrontConfigs.APIUrl;

                if (Mock && _IsDebugMode) {
                    apiUrl = 'http://localhost:3001';
                }

                if (apiUrl.endsWith('/')) {
                    apiUrl = apiUrl.substr(0, apiUrl.length - 1);
                }
                if (endPoint.startsWith('/')) {
                    endPoint = endPoint.substr(1, endPoint.length - 1);
                }

                if (versao && versao > 0) {
                    return `${apiUrl}/v${versao}/${endPoint}`;
                }

                return `${apiUrl}/${endPoint}`;


            },
            DoFetch: (Url, TokenOrHeader, Params, StartCallBack, DoneCallBack, ContentType, Metodo, UseFormData) => {


                let ControlTag = null;

                if (StartCallBack && typeof StartCallBack === 'function') {
                    ControlTag = StartCallBack(Url, Params, Metodo);
                }

                const Headers = Me.ObterHeader(TokenOrHeader);

                const RequestOptions = {
                    method: Metodo,
                    headers: Headers,
                    mode: 'cors'
                };

                if (Metodo !== 'GET' && Metodo !== 'DELETE') {

                    Headers['Content-Type'] = ContentType;
                    RequestOptions.body = Me.ObterBody(Params, UseFormData);

                }

                const request = new window.Request(Url, RequestOptions);

                let currentContent;
                let RequestError;
                let ResponseStatus;

                if (InDebugMode()) {
                    console.log('Requisitando: ', request.url);
                }

                let MainError;

                window.fetch(request)
                    .then((response) => {

                        RequestError = !response.ok;
                        ResponseStatus = response.status + response.statusText;

                        const ResponseContentType = response.headers.get('Content-Type');

                        if (ResponseContentType) {
                            if (ResponseContentType.startsWith('application/json')) {
                                currentContent = 'JSON';
                                return response.json();

                            } else if (ResponseContentType.startsWith('text/')) {
                                currentContent = 'TEXT';
                                return response.text();
                            } else {
                                currentContent = 'BYTES';
                                return response.blob();
                            }
                        }

                        currentContent = 'EMPTY';

                    }).then((data) => {

                    const Tipo = currentContent;

                    if (RequestError && InDebugMode() && data) {

                        const spacing = '5px';
                        const styles = `padding: 0 ${spacing}; background-color: #ccc; color: black;`;

                        if (currentContent !== 'BYTES') {
                            console.log(`%cResposta:`, styles, data);
                        } else {
                            console.log(`%cResposta:`, styles, '[BINARIO]');
                        }

                    }

                    try {

                        switch (currentContent) {
                            case 'BYTES':
                                break;
                            case 'JSON':
                                try {
                                    if (typeof data === 'string') {
                                        data = JSON.parse(data);
                                    }

                                    if (Object.prototype.hasOwnProperty.call(data, 'success')) {
                                        if (!data.success) {
                                            if (InDebugMode() && !RequestError) {
                                                const spacing = '5px';
                                                const styles = `padding: ${spacing}; background-color: orange; color: black;`;

                                                console.log(`%cRequest bem sucedido, porém com retorno de insucesso pelo endpoint: ↓`, styles, data);
                                            }
                                            try {
                                                DoneCallBack(false,
                                                    {type: 'ERROR', payload: data.Error},
                                                    ControlTag);
                                            } catch (e) {
                                                MainError = e;
                                                throw e;
                                            }
                                            return;
                                        }
                                    }


                                } catch (e) {

                                    if (InDebugMode()) {
                                        const spacing = '5px';
                                        const styles = `padding: ${spacing}; background-color: red; color: white;`;

                                        console.log(`%cRequest bem sucedido, porém com erro de parser do JSON: ↓`, styles);
                                        console.log(data);
                                    }

                                    try {
                                        const Ret = {
                                            type: 'ERROR',
                                            payload: {
                                                error: 'Os dados retornados não puderam ser convertidos em um objeto devido a uma má formatação do JSON retornado.'
                                            }
                                        };
                                        DoneCallBack(false, Ret, ControlTag);
                                    } catch (ex) {
                                        MainError = ex;
                                        throw ex;
                                    }

                                    return;
                                }

                                break;
                            default:
                                break;
                        }
                        if (InDebugMode()) {
                            const spacing = '5px';

                            const BG = (RequestError) ? 'red' : 'green';
                            const MSG = (RequestError) ? 'Requisição Ocorrida Com Erro' : 'Requisição Ocorrida com Sucesso';
                            const styles = `padding: ${spacing}; background-color: ${BG}; color: white;`;

                            if (!data) {
                                data = '[SEM DADOS] ' + ResponseStatus;
                            }
                            console.log(`%c${MSG}`, styles, data);
                        }

                        try {
                            let Type = Tipo;
                            if (Tipo === 'EMPTY') {
                                data = '';
                                Type = 'NOT AVAIL';
                            }
                            DoneCallBack(!RequestError, {type: Type, payload: data}, ControlTag);
                        } catch (ex3) {
                            MainError = ex3;
                            throw ex3;
                        }


                    } catch (ex1) {
                        throw ex1;
                    }

                }).catch((err) => {
                    if (!MainError) {
                        DoneCallBack(false, {success: false, payload: err}, ControlTag);
                    } else {
                        throw MainError;
                    }

                });

            },
            ObterHeader: (TokenOrHeader) => {

                if (!TokenOrHeader) {
                    return {};
                }

                switch (Me.GetType(TokenOrHeader)) {
                    case 'String':
                        return {'Authorization': `token ${TokenOrHeader}`};
                    case 'Object':
                        return TokenOrHeader;
                    default:
                        throw 'O parâmetro header de chamada de API do JSCore, deve ser um token (String) ou um objeto';
                }

            },
            GetType: (object) => {

                const stringConstructor = 'test'.constructor;
                const arrayConstructor = [].constructor;
                const objectConstructor = ({}).constructor;

                if (object === null) {
                    return 'null';
                }
                if (object === undefined) {
                    return 'undefined';
                }
                if (object.constructor === stringConstructor) {
                    return 'String';
                }
                if (object.constructor === arrayConstructor) {
                    return 'Array';
                }
                if (object.constructor === objectConstructor) {
                    return 'Object';
                }
                {
                    return 'desconhecido';
                }
            },
            ObterBody: (Params, UseFormData) => {

                if (!Params) {
                    return null;
                }

                if (UseFormData) {
                    if (!(Params instanceof FormData)) {
                        return Me.EncodeURLFormData(Me.JsonToFormData(Params));
                    } else {
                        return Params;
                    }
                } else {

                    if (typeof Params === 'object') {
                        return JSON.stringify(Params);
                    } else {
                        return Params.toString();
                    }

                }

            },
            EncodeURLFormData: (FormData) => {

                let StrRet = '';

                function Encode(Str) {
                    return encodeURIComponent(Str).replace(/%20/g, '+');
                }

                for (var KeyVal of FormData.entries()) {
                    if (typeof KeyVal[1] == 'string') {
                        StrRet += ((StrRet.length > 0) ? '&' : '') + Encode(KeyVal[0]) + '=' + Encode(KeyVal[1]);
                    }
                }
                return StrRet;
            },
            JsonToFormData: (Params) => {

                function isJsonObject(val) {
                    return !isArray(val) && typeof val === 'object' && !!val && !(val instanceof Blob) && !(val instanceof Date);
                }

                function isArray(val) {
                    return {}.toString.call(val) === '[object Array]';
                }


                function ConversaoRecursiva(jsonObject, parentKey, FormDataAcumulado) {

                    const FData = FormDataAcumulado || new FormData();

                    let Index = 0;

                    for (let key in jsonObject) {

                        if (!jsonObject.hasOwnProperty(key)) {
                            Index++;
                            continue;
                        }

                        let propName = parentKey || key;
                        const propValue = jsonObject[key];


                        if (parentKey && isJsonObject(jsonObject)) {
                            propName = parentKey + '[' + key + ']';
                        }

                        if (parentKey && isArray(jsonObject)) {
                            if (isArray(propValue)) {
                                propName = parentKey + '[' + Index + ']';
                            } else {
                                propName = parentKey + '[]';
                            }
                        }

                        if (isArray(propValue) || isJsonObject(propValue)) {

                            ConversaoRecursiva(propValue, propName, FData);

                        } else if (propValue instanceof FileList) {
                            for (let j = 0; j < propValue.length; j++) {
                                FData.append(propName + '[' + j + ']', propValue.item(j));
                            }
                        } else if (propValue instanceof Blob) {
                            FData.append(propName, propValue, propValue.name);
                        } else if (propValue instanceof Date) {
                            FData.append(propName, propValue.toISOString());
                        } else if (propValue !== null && propValue !== undefined) {
                            FData.append(propName, propValue);
                        }

                        Index++;
                    }
                    return FData;
                }

                return ConversaoRecursiva(Params);


            }
        };

        const APIRet = {
            MapEndPoint: Me.MontarUrl,
            Get: (url, tokenOrHeader, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, null, startCallback, doneCallBack, null, 'GET', false);
            },
            PostForm: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'application/x-www-form-urlencoded', 'POST', true);
            },
            PostJson: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'application/json', 'POST', false);
            },
            PostBytes: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'multipart/form-data', 'POST', false);
            },
            PutForm: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'application/x-www-form-urlencoded', 'PUT', true);
            },
            PutJson: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'application/json', 'PUT', false);
            },
            PutBytes: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'multipart/form-data', 'PUT', false);
            },
            PatchForm: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'application/x-www-form-urlencoded', 'PATCH', true);
            },
            PatchJson: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'application/json', 'PATCH', false);
            },
            PatchBytes: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, 'multipart/form-data', 'PATCH', false);
            },
            Delete: (url, tokenOrHeader, params, startCallback, doneCallBack) => {
                Me.DoFetch(url, tokenOrHeader, params, startCallback, doneCallBack, null, 'DELETE', false);
            },
            TryGetError: (Dados, Default = null) => {


                if (!Default) {
                    Default = 'Ocorreu um erro desconhecido';
                }
                if (!Dados) {
                    return Default;
                }
                if (!Dados.hasOwnProperty('payload')) {
                    return Dados.toString();
                }


                if (Dados.payload.error || Dados.payload.erro) {

                    const ErrObj = Dados.payload.error || Dados.payload.erro;

                    if (Array.isArray(ErrObj)) {
                        ErrObj.error = ErrObj;
                    }

                    const Err = ErrObj.error || ErrObj.erro;

                    if (Err.uiMessage) {
                        return Err.uiMessage;
                    } else {
                        if (typeof (Err) === 'string') {
                            return Err;
                        }

                        if (Array.isArray(Err)) {
                            return Err.map(x => x + '\n').join();
                        }

                        return Err;
                    }

                }

                return Default;
            },
            DisplayErro: (Dados, Default = null, Title = null) => {

                if (!Title) {
                    Title = 'Erro Ocorrido';
                }

                // ReSharper disable once VariableUsedInInnerScopeBeforeDeclared
                Popup.Toast.Erro(APIRet.TryGetError(Dados, Default), Title);
            }

        };

        Object.defineProperties(APIRet,
            {
                'Token': {
                    get: () => {
                        return window.FrontConfigs.Sessao.Token;
                    }
                },
                'APIHost': {
                    get: () => {
                        return window.FrontConfigs.APIUrl;
                    }
                }
            });

        return APIRet;
    })();

    //=========================================================
    //  Popups
    //=========================================================
    const Popup = (() => {

        let _Confirm;

        function ToastControl() {

            if (!window.iziToast) {
                if (InDebugMode) {
                    console.warn('O componente IziToast Toast não está disponível.');
                    return;
                }
            }

            function ObterToastConfigs(Configs, Mensagem, Titulo, BgColor, IconColor, Icon, CssClass, MessageColor, TitleColor) {

                const Cfgs = Configs || {};

                if (Cfgs.timeOut !== null && Cfgs.timeOut !== undefined) {
                    Cfgs.timeout = Cfgs.timeOut;
                }

                if (Cfgs.timeout === null || Cfgs.timeout === undefined) {
                    Cfgs.timeout = 5000;
                }

                const Ret = {
                    timeout: Cfgs.timeout,
                    transitionOut: Cfgs.transitionOut || 'slide',
                    layout: Cfgs.layout || 2,
                    animateInside: Cfgs.animateInside || false,
                    position: Cfgs.position || 'bottomCenter',
                    title: Titulo || '',
                    backgroundColor: Cfgs.backgroundColor || BgColor,
                    iconColor: Cfgs.iconColor || IconColor,
                    icon: Cfgs.icon || Icon,
                    class: Cfgs.class || CssClass,
                    message: Mensagem
                };

                if (MessageColor) {
                    Ret.messageColor = MessageColor;
                }

                if (TitleColor) {
                    Ret.titleColor = TitleColor;
                }


                return Ret;
            }

            const ToastCnt = {
                Erro: (Mensagem, Titulo, Configs) => {
                    ToastCnt.Show(ObterToastConfigs(Configs, Mensagem, Titulo || 'Erro Ocorrido', '#ffa3a3', '#ff0000', 'fa-regular fa-circle-xmark', 'izitoast-erro'));
                },
                Sucesso: (Mensagem, Titulo, Configs) => {
                    ToastCnt.Show(ObterToastConfigs(Configs, Mensagem, Titulo || 'Feito!', '#339437', '#b8ff66', 'fa-light fa-circle-check', 'izitoast-erro', 'white', 'white'));
                },
                Info: (Mensagem, Titulo, Configs) => {
                    ToastCnt.Show(ObterToastConfigs(Configs, Mensagem, Titulo || 'Info', '#2196f3', 'white', 'fa-light fa-circle-info', 'izitoast-info', 'white', 'white'));
                },
                Alerta: (Mensagem, Titulo, Configs) => {
                    ToastCnt.Show(ObterToastConfigs(Configs, Mensagem, Titulo || 'Atenção!', '#ffe7c5', 'orange', 'fa-light fa-triangle-exclamation', 'izitoast-alerta'));
                },
                Show: (Configs) => {
                    window.iziToast.show(Configs);
                }
            }

            return ToastCnt;

        }

        function ConfirmControl() {

            if (!window.iziToast) {
                if (InDebugMode) {
                    console.warn('O componente IziToast Toast não está disponível.');
                    return;
                }
            }

            function CriarBotoesSN(ResultCallBack, DangerBtn) {

                function Hide(instance, toast) {
                    instance.hide({transitionOut: 'fadeOut'}, toast, 'button');
                }

                const Classes = ['success', 'danger'];
                if (DangerBtn === 1) {
                    Classes[0] = 'danger';
                    Classes[1] = 'success';
                }

                const BtnSim = `<button class="btn btn-sm btn-${Classes[0]}">Sim</button>`;
                const BtnNao = `<button class="btn btn-sm btn-${Classes[1]}">Não</button>`;

                return [
                    [BtnSim, (instance, toast) => {
                        Hide(instance, toast);
                        if (ResultCallBack) ResultCallBack(true, instance.children[toast.dataset.izitoastRef].ToastReturnData);
                    }],
                    [BtnNao, (instance, toast) => {
                        Hide(instance, toast);
                        if (ResultCallBack) ResultCallBack(false, instance.children[toast.dataset.izitoastRef].ToastReturnData);
                    }]
                ];
            }

            function DoConfirm(Mensagem, ResultCallBack, Titulo, RetData, DangerBtn, Configs) {

                const Cfgs = Configs || {
                    transition: 'bounceInDown',
                    imageWidth: '7rem',
                    iconColor: 'var(--bg)',
                    maxWidth: 350
                };

                Cfgs.class = 'izi-confirm';
                Cfgs.timeout = false;
                Cfgs.close = false;
                Cfgs.overlay = true;
                Cfgs.animateInside = false;
                Cfgs.displayMode = 'once';
                Cfgs.title = Titulo || '';
                Cfgs.message = Mensagem;
                Cfgs.position = 'center';
                Cfgs.layout = 2;
                Cfgs.drag = false;
                Cfgs.icon = 'icon-question3';
                Cfgs.zindex = 2000;
                if (!Cfgs.buttons) {
                    Cfgs.buttons = CriarBotoesSN(ResultCallBack, DangerBtn);
                }

                Cfgs.clientOnOpening = Cfgs.onOpening;
                Cfgs.ToastReturnData = RetData;

                Cfgs.onOpening = (data, inst) => {

                    $('.iziToast-body', inst).css('padding-left', '54px');
                    $(inst).css('padding-right', '5px');

                    if (Cfgs.clientOnOpening) {
                        Cfgs.clientOnOpening(data, inst);
                    }

                }


                iziToast.show(Cfgs);

            }

            return {
                Confirmar: DoConfirm
            };
        }

        function ModalControl() {

            const BGCor = getComputedStyle($('.navbar-dark')[0]).getPropertyValue('--navbar-bg');
            $.fn.iziModal.defaults.headerColor = BGCor;

            const Me = {
                ShowModal: (Conteudo, Titulo, Volatil, OpenCallBack, ShowCallBack, ClosingCallBack, ClosedCallBack, IziOptions) => {

                    IziOptions = $.extend({}, $.fn.iziModal.defaults, IziOptions);

                    if (Titulo) {
                        IziOptions.title = Titulo;
                    }

                    if (!Volatil) {
                        IziOptions.closeButton = true;
                        IziOptions.closeOnEscape = false;
                        IziOptions.overlayClose = false;
                    }

                    const OriginalCallBack = ClosedCallBack || IziOptions.onClosed;

                    IziOptions.onOpened = ShowCallBack || IziOptions.onOpened;
                    IziOptions.onOpening = OpenCallBack || IziOptions.onOpening;
                    IziOptions.onClosing = ClosingCallBack || IziOptions.onClosing;
                    IziOptions.onClosed = function () {
                        arguments[0].$element[0].remove();
                        OriginalCallBack()
                    }

                    let $Conteudo = null;

                    if (typeof (Conteudo) === 'string') {

                        $Conteudo = $(Conteudo);

                        if (!$Conteudo[0].parentElement) {
                            const ContCopy = Conteudo.replace('\n', '').replace('\r', '').replace('\f', '');
                            if (ContCopy.trim().startsWith('<')) {

                                let ContID = $(Conteudo).prop('id');
                                if (!ContID) {
                                    ContID = JSCore.GUID();
                                    $Conteudo.prop('id', ContID);

                                }

                                $('body').append($Conteudo);
                                $Conteudo = $(`#${ContID}`);
                            }
                        }

                    } else {
                        $Conteudo = $(Conteudo);
                    }

                    return Me.Open($Conteudo, IziOptions);

                },
                Open: ($Conteudo, Options) => {

                    const __Modal = $Conteudo.iziModal(Options);
                    __Modal.iziModal('open');

                    return (function (ModalInstance) {

                        return {
                            Close: () => {
                                $(ModalInstance).iziModal('close');
                            }
                        }
                    })(__Modal);
                }
            }
            return {
                Show: Me.ShowModal,
                Open: Me.Open
            }
        }

        const Retorno = {
            Confirm: (Mensagem, ResultCallBack, Titulo, RetData, DangerBtn = 2, Configs) => {
                if (!_Confirm) _Confirm = new ConfirmControl();
                _Confirm.Confirmar(Mensagem, ResultCallBack, Titulo, RetData, DangerBtn, Configs);
            }
        };

        Object.defineProperties(Retorno,
            {
                'Toast': {
                    get: () => {
                        return ToastControl();
                    }
                },
                'Modal': {
                    get: () => {
                        return new ModalControl();
                    }
                }
            });

        return Retorno;
    })();

    //=========================================================
    //  Utils
    //=========================================================
    const Utils = (() => {

        const UtilsInner = {
            NotImplemented: () => {
                JSCore.Toast.Erro('Este recurso está em desenvolvimento e ainda não está disponível nesta versão.', 'Em Desenvolvimento');
            },
            GUID: () => {
                return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g,
                    function (c) {
                        const r = Math.random() * 16 | 0, v = c === 'x' ? r : (r & 0x3 | 0x8);
                        return v.toString(16);
                    });
            },
            LaddaBind: (Selector = null) => {

                const CLASS_LADDA_SELECTOR = '.js-spin-button';

                let elems;
                if (!Selector) {
                    elems = Array.prototype.slice.call(document.querySelectorAll(CLASS_LADDA_SELECTOR));
                } else {
                    const $El = $(Selector);
                    //Verifica se o seletor é um container  
                    if ($El.length === 1 && !$El.hasClass(CLASS_LADDA_SELECTOR)) {
                        elems = $(CLASS_LADDA_SELECTOR, $El).get();
                    } else {
                        elems = $(Selector).get();
                    }
                }

                elems.forEach(function (el) {
                    if (!el.spin) {
                        window.Ladda.bind(el);
                    }
                });
            },
            LaddaStop: (obj) => {


                if (!obj) return;

                const f = JSCore.Utils.LaddaStop;

                if (typeof (obj) == 'string') {
                    const $el = $(obj);
                    if ($el.length > 0) ;
                    f($el.get());
                    return;
                }

                if (Array.isArray(obj)) {
                    obj.forEach((p1, p2) => {
                        (typeof (p1) === 'number') ? f(p2) : f(p1);
                    });
                    return;
                }

                if (obj.hasOwnProperty('currentTarget')) {
                    f(obj.currentTarget);
                    return;
                }
                if (obj.hasOwnProperty('target')) {
                    f(obj.target);
                    return;
                }

                if (obj.spin) {
                    setTimeout(() => {
                        obj.spin.stop();
                    }, 50);
                }
            },
            Lock: (Seletor, Mensagem = 'Carregando...', Horizontal = false, IconSz = null) => {


                function Instance(SeletorInterno, MensagemInterna, EhHorizontal, sz) {

                    let _CallBack = null;
                    const _SeletorInterno = SeletorInterno;

                    const Ret = {

                        Lock: () => {

                            $(SeletorInterno).waitMe({
                                effect: 'timer',
                                text: MensagemInterna,
                                bg: 'rgba(255, 255, 255, 0.5)',
                                color: '#999',
                                maxSize: (sz) ? sz : '',
                                waitTime: -1,
                                textPos: (EhHorizontal) ? 'horizontal' : 'vertical',
                                fontSize: '',
                                source: '',
                                onClose: function (el) {
                                    if (_CallBack && typeof (_CallBack) === 'function') {
                                        _CallBack(el);
                                    }
                                }
                            });

                        },

                        Unlock: () => {
                            $(_SeletorInterno).waitMe('hide');
                        }

                    }

                    Ret.Lock();

                    const ObjRet = {
                        UnLock: Ret.Unlock
                    };

                    Object.defineProperty(
                        ObjRet,
                        'OnClose',
                        {
                            get: () => _CallBack,
                            set: (value) => _CallBack = value
                        });

                    return ObjRet;
                }


                return new Instance(Seletor, Mensagem, Horizontal, IconSz);
            },
            ToNum: (value) => {

                if (!value) return null;

                value = value.toString().replace(/[^0-9,-]+/gi, '');
                value = value.replaceAll(',', '.');

                return isNaN(value) ? null : parseFloat(value);
            },
            ScrollTo(Selector, OffSetY = 16) {

                const $El = $(Selector);
                const El = $El[0];
                if ($El.length === 0) {
                    console.warn('Solicitado o scroll para um elemento inexistente', Selector);
                }

                const Wrap = document.querySelector('.content-inner');


                if (OffSetY > 0) {
                    const navBarHeighth = $('.js-navbar-main')[0].getBoundingClientRect().height;


                    const ScrollFunc = function (event) {
                        const Cords = El.getBoundingClientRect();
                        if (navBarHeighth === Math.round(Cords.top)) {
                            Wrap.removeEventListener('scroll', ScrollFunc);
                            Wrap.scrollBy(0, -1 * OffSetY);
                        }

                    }

                    Wrap.addEventListener('scroll', ScrollFunc);
                }

                $El[0].scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });

            },
            ToIntOu(Valor, Default) {

                if (!Valor) {
                    return Default
                }

                if (typeof Valor == 'numberic') {
                    return Valor;
                }

                if (typeof Valor !== 'string') {
                    return Default;
                }

                if (Valor.length === 0) {
                    return Default;
                }

                return isNaN(Valor) ? Default : parseInt(Valor);

            },
            MonitorarEnterEscape: (Selector, EnterCallBack, EscapeCallBack) => {

                $(Selector).on('keyup', (e) => {

                    let CB;

                    if (e.keyCode === 13 || e.which === 13) {
                        CB = EnterCallBack;
                    } else if (e.keyCode === 27 || e.which === 13) {
                        CB = EscapeCallBack;
                    }

                    if (CB) {
                        try {
                            if (typeof (CB) === 'function') {
                                CB(e);
                            } else {
                                console.log('O callback deve ser uma função');
                            }

                        } catch (e) {
                            throw e;
                        }
                    }

                });

            }
        }

        return UtilsInner;

    })();

    //=========================================================
    //  Combos
    //=========================================================
    const Combos = (() => {

        const ComboRet = {
            Sort: (selector) => {

                let options = $('option', $(selector));

                if (options.length === 0) {
                    return;
                }

                if (options[0].dataset.nulloption) {
                    options = $(options).slice(1, options.length);
                }

                const arr = options.map(function (_, o) {
                    return {
                        t: $(o).text(),
                        v: o.value
                    };
                }).get();
                arr.sort(function (o1, o2) {
                    return o1.t > o2.t ? 1 : o1.t < o2.t ? -1 : 0;
                });
                options.each(function (i, o) {
                    o.value = arr[i].v;
                    $(o).text(arr[i].t);
                });

            },
            SelectID: (selector, value) => {

                $(selector).val(value);
                $(selector).get(0).dispatchEvent(new Event('change'));

            },
            IsSelecionado: (selector) => {

                const $optionSel = $('option:selected', $(selector));
                if ($optionSel.length === 0) {
                    return false;
                }

                if ($optionSel.attr('data-nulloption') === 'true') {
                    return false;
                }
                return !($optionSel.attr('value') === undefined || $optionSel.attr('value') === null);

            },
            ObterOptionsPeloValor: (selector, value) => {

                const options = $('option', $(selector));

                if (options.length === 0) {
                    return undefined;
                }

                const ret = [];

                options.each(function (i, o) {
                    if (o.getAttribute('value') === value.toString()) {
                        ret.push(o);
                    }
                });

                if (ret.length === 1) {
                    return ret[0];
                } else if (ret.length === 0) {
                    return undefined;
                } else {
                    return ret;
                }

            },
            ObterOptionSelecionado: (selector) => {

                const $optionSel = $('option:selected', $(selector));
                return $optionSel[0];
            },
            ObterSelecao: (selector) => {

                const $optionSel = $('option:selected', $(selector));

                return {
                    text: $optionSel.text(),
                    value: $optionSel.attr('value')
                };

            },
            ContemID: (selector, value) => {

                var options = $('option', $(selector));

                if (options.length === 0) {
                    throw 'O seletor não retornou nenhum select';
                }

                var ret = false;

                options.each(function (i, o) {
                    if (o.getAttribute('value') === value.toString()) {
                        ret = true;
                    }
                });

                return ret;
            },
            SelecionarPeloValue: (selector, value) => {

                $('option:selected', $(selector)).attr('selected', '');
                const opt = ComboRet.ObterOptionsPeloValor(selector, value);
                if (!opt) {
                    return;
                }

                let $opt = $(opt);

                if ($opt.length > 1) {
                    $opt = $($opt.get(0));
                }

                $opt.prop('selected', 'selected');

            },
            PreencherCombo(selector, dados, inserirSelecione = true) {

                var html = '';

                if (inserirSelecione) {
                    html = '<option data-nulloption="true">Selecione...</option>';
                }

                if (!dados || !({}.toString.call(dados) === '[object Array]')) {
                    $(selector).html(html);
                    return;
                }

                dados.iterate((o) => {

                    html += `<option value="${o.value}">${o.text}</option>`;

                });

                $(selector).html(html);
            }
        }

        return ComboRet;

    })();

    //=========================================================
    //  Masks
    //=========================================================
    const Masks = (() => {

        const Me = {
            Moeda: (Selector) => {

                const Configs = {
                    mask: 'R$ num',  // habilita a mascara
                    overwrite: true,
                    autofix: false,
                    lazy: true,
                    blocks: {
                        num: {
                            mask: Number,
                            scale: 2,  // ´digitos após o separador decimal
                            signed: false,
                            thousandsSeparator: '.',
                            padFractionalZeros: true,  // se true, adiciona zeros fracionários
                            normalizeZeros: true,  // adiciona ou remove zeros do final
                            radix: ',',  // delimitados fracional
                            mapToRadix: [',']  // simbolos para processar fração
                        }
                    }
                }

                return Me.Mask(Selector, Configs);

            },
            Hora: (Selector) => {

                const Configs = {
                    overwrite: true,
                    autofix: true,
                    mask: "HH{:}mm",
                    lazy: true,
                    blocks: {
                        HH: {
                            mask: function (value) {
                                if (isNaN(value)) {
                                    return false;
                                }
                                const int_value = parseInt(value);
                                return value.length < 3 && 0 <= int_value && int_value <= 24;
                            },
                            maxLength: 2
                        },
                        mm: {
                            mask: IMask.MaskedRange,
                            placeholderChar: "0",
                            from: 0,
                            to: 59,
                            maxLength: 2
                        }
                    }
                }

                return Me.Mask(Selector, Configs);
            },
            Telefone: (Selector) => {

                const Configs = {
                    overwrite: true,
                    autofix: true,
                    mask: [
                        {
                            mask: '(00) 0000-0000'
                        },
                        {
                            mask: '(00) 90000-0000'
                        }
                    ],
                    lazy: true,
                }

                return Me.Mask(Selector, Configs);
            },
            Mask(Seletor, Configs) {

                const $El = $(Seletor);
                if ($El.length === 0) return null;

                if ($El.length > 1) {

                    const ret = [];

                    $El.each((_, o) => {
                        o.Mask = IMask(o, Configs);
                        ret.push(o.Mask);
                    });

                    return ret;
                }


                $El[0].Mask = IMask($El[0], Configs);
                return $El[0].Mask;

            }
        }

        return Me;

    })();

    //=========================================================
    //  Log
    //=========================================================
    const Logs = (() => {


        function SentryLog(Titulo, Any, level) {


            if (typeof (Any) === 'object') {
                window.Sentry.addBreadcrumb({
                    category: 'debug',
                    message: 'Informação Capturada',
                    data: Any,
                    level: 'debug'
                });

                window.Sentry.withScope(function (scope) {
                    scope.clear();
                    scope.setLevel('info');

                    if (level === 'error') {
                        window.Sentry.captureException(new Error(`[${level.toUpperCase()}] ${(Titulo || 'Ocorrência')}`));
                    } else {
                        window.Sentry.captureMessage(`[${level.toUpperCase()}] ${(Titulo || 'Ocorrência')}`);
                    }

                });

            } else {

                window.Sentry.addBreadcrumb({
                    category: 'debug',
                    message: Any,
                    level: 'debug'
                });

                window.Sentry.withScope(function (scope) {
                    scope.setLevel(level);

                    if (level === 'error') {
                        window.Sentry.captureException(new Error(`[${level.toUpperCase()}] ${Titulo || Any}`));
                    } else {
                        window.Sentry.captureMessage(`[${level.toUpperCase()}] ${Titulo || Any}`);
                    }
                });

            }

        }

        return {
            Erro: (Any, Titulo = null) => {

                if (_IsDebugMode) {
                    console.error(Any, Titulo);
                    return;
                }
                SentryLog(Titulo, Any, 'error');

            },
            Warning: (Any, Titulo = null) => {

                if (_IsDebugMode) {
                    console.warn(Any, Titulo);
                    return;
                }
                SentryLog(Titulo, Any, 'warning');

            },
            Info: (Any, Titulo = null) => {

                if (_IsDebugMode) {
                    console.log(Any, Titulo);
                    return;
                }
                SentryLog(Titulo, Any, 'info');

            },
            RequestErro(Obj) {

                if (_IsDebugMode) return;
                window.Sentry.addBreadcrumb({
                    category: 'debug',
                    message: 'Dados de resposta da requisição',
                    data: Obj,
                    level: 'warning'
                });

                window.Sentry.withScope(function (scope) {
                    scope.setLevel('error');
                    window.Sentry.captureException(new Error('Request Erro'));
                });
            }
        }

    })();

    console.info('JSCore carregado corretamente.');

    Inicializacao.Init();

    return {
        Pronto: Inicializacao.Pronto,
        API: API,
        Popup: Popup,
        IsDebugMode: InDebugMode(),
        GUID: Utils.GUID,
        Lock: Utils.Lock,
        Combos: Combos,
        Utils: Utils,
        Masks: Masks,
        Log: Logs
    };


})(window.$);