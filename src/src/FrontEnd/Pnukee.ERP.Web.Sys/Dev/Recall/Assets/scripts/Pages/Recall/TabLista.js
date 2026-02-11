var MD5 = function (d) {
    var r = M(V(Y(X(d), 8 * d.length)));
    return r.toLowerCase();
};

function M(d) {
    for (var _, m = "0123456789ABCDEF", f = "", r = 0; r < d.length; r++) _ = d.charCodeAt(r), f += m.charAt(_ >>> 4 & 15) + m.charAt(15 & _);
    return f;
}

function X(d) {
    for (var _ = Array(d.length >> 2), m = 0; m < _.length; m++) _[m] = 0;
    for (m = 0; m < 8 * d.length; m += 8) _[m >> 5] |= (255 & d.charCodeAt(m / 8)) << m % 32;
    return _;
}

function V(d) {
    for (var _ = "", m = 0; m < 32 * d.length; m += 8) _ += String.fromCharCode(d[m >> 5] >>> m % 32 & 255);
    return _;
}

function Y(d, _) {
    d[_ >> 5] |= 128 << _ % 32, d[14 + (_ + 64 >>> 9 << 4)] = _;
    for (var m = 1732584193, f = -271733879, r = -1732584194, i = 271733878, n = 0; n < d.length; n += 16) {
        var h = m, t = f, g = r, e = i;
        f = md5_ii(f = md5_ii(f = md5_ii(f = md5_ii(f = md5_hh(f = md5_hh(f = md5_hh(f = md5_hh(f = md5_gg(f = md5_gg(f = md5_gg(f = md5_gg(f = md5_ff(f = md5_ff(f = md5_ff(f = md5_ff(f, r = md5_ff(r, i = md5_ff(i, m = md5_ff(m, f, r, i, d[n + 0], 7, -680876936), f, r, d[n + 1], 12, -389564586), m, f, d[n + 2], 17, 606105819), i, m, d[n + 3], 22, -1044525330), r = md5_ff(r, i = md5_ff(i, m = md5_ff(m, f, r, i, d[n + 4], 7, -176418897), f, r, d[n + 5], 12, 1200080426), m, f, d[n + 6], 17, -1473231341), i, m, d[n + 7], 22, -45705983), r = md5_ff(r, i = md5_ff(i, m = md5_ff(m, f, r, i, d[n + 8], 7, 1770035416), f, r, d[n + 9], 12, -1958414417), m, f, d[n + 10], 17, -42063), i, m, d[n + 11], 22, -1990404162), r = md5_ff(r, i = md5_ff(i, m = md5_ff(m, f, r, i, d[n + 12], 7, 1804603682), f, r, d[n + 13], 12, -40341101), m, f, d[n + 14], 17, -1502002290), i, m, d[n + 15], 22, 1236535329), r = md5_gg(r, i = md5_gg(i, m = md5_gg(m, f, r, i, d[n + 1], 5, -165796510), f, r, d[n + 6], 9, -1069501632), m, f, d[n + 11], 14, 643717713), i, m, d[n + 0], 20, -373897302), r = md5_gg(r, i = md5_gg(i, m = md5_gg(m, f, r, i, d[n + 5], 5, -701558691), f, r, d[n + 10], 9, 38016083), m, f, d[n + 15], 14, -660478335), i, m, d[n + 4], 20, -405537848), r = md5_gg(r, i = md5_gg(i, m = md5_gg(m, f, r, i, d[n + 9], 5, 568446438), f, r, d[n + 14], 9, -1019803690), m, f, d[n + 3], 14, -187363961), i, m, d[n + 8], 20, 1163531501), r = md5_gg(r, i = md5_gg(i, m = md5_gg(m, f, r, i, d[n + 13], 5, -1444681467), f, r, d[n + 2], 9, -51403784), m, f, d[n + 7], 14, 1735328473), i, m, d[n + 12], 20, -1926607734), r = md5_hh(r, i = md5_hh(i, m = md5_hh(m, f, r, i, d[n + 5], 4, -378558), f, r, d[n + 8], 11, -2022574463), m, f, d[n + 11], 16, 1839030562), i, m, d[n + 14], 23, -35309556), r = md5_hh(r, i = md5_hh(i, m = md5_hh(m, f, r, i, d[n + 1], 4, -1530992060), f, r, d[n + 4], 11, 1272893353), m, f, d[n + 7], 16, -155497632), i, m, d[n + 10], 23, -1094730640), r = md5_hh(r, i = md5_hh(i, m = md5_hh(m, f, r, i, d[n + 13], 4, 681279174), f, r, d[n + 0], 11, -358537222), m, f, d[n + 3], 16, -722521979), i, m, d[n + 6], 23, 76029189), r = md5_hh(r, i = md5_hh(i, m = md5_hh(m, f, r, i, d[n + 9], 4, -640364487), f, r, d[n + 12], 11, -421815835), m, f, d[n + 15], 16, 530742520), i, m, d[n + 2], 23, -995338651), r = md5_ii(r, i = md5_ii(i, m = md5_ii(m, f, r, i, d[n + 0], 6, -198630844), f, r, d[n + 7], 10, 1126891415), m, f, d[n + 14], 15, -1416354905), i, m, d[n + 5], 21, -57434055), r = md5_ii(r, i = md5_ii(i, m = md5_ii(m, f, r, i, d[n + 12], 6, 1700485571), f, r, d[n + 3], 10, -1894986606), m, f, d[n + 10], 15, -1051523), i, m, d[n + 1], 21, -2054922799), r = md5_ii(r, i = md5_ii(i, m = md5_ii(m, f, r, i, d[n + 8], 6, 1873313359), f, r, d[n + 15], 10, -30611744), m, f, d[n + 6], 15, -1560198380), i, m, d[n + 13], 21, 1309151649), r = md5_ii(r, i = md5_ii(i, m = md5_ii(m, f, r, i, d[n + 4], 6, -145523070), f, r, d[n + 11], 10, -1120210379), m, f, d[n + 2], 15, 718787259), i, m, d[n + 9], 21, -343485551), m = safe_add(m, h), f = safe_add(f, t), r = safe_add(r, g), i = safe_add(i, e)
    }
    return Array(m, f, r, i);
}

function md5_cmn(d, _, m, f, r, i) {
    return safe_add(bit_rol(safe_add(safe_add(_, d), safe_add(f, i)), r), m)
}

function md5_ff(d, _, m, f, r, i, n) {
    return md5_cmn(_ & m | ~_ & f, d, _, r, i, n);
}

function md5_gg(d, _, m, f, r, i, n) {
    return md5_cmn(_ & f | m & ~f, d, _, r, i, n);
}

function md5_hh(d, _, m, f, r, i, n) {
    return md5_cmn(_ ^ m ^ f, d, _, r, i, n);
}

function md5_ii(d, _, m, f, r, i, n) {
    return md5_cmn(m ^ (_ | ~f), d, _, r, i, n);
}

function safe_add(d, _) {
    var m = (65535 & d) + (65535 & _);
    return (d >> 16) + (_ >> 16) + (m >> 16) << 16 | 65535 & m;
}

function bit_rol(d, _) {
    return d << _ | d >>> 32 - _;
}

const TabListaControl = function (JSCore, $, RecallID, AutoInit = true) {

    const _UseMock = JSCore.IsDebugMode && false;

    let _ScanTimer = null;
    const APIMediaEndpoint = JSCore.API.MapEndPoint(1, `/recall/admin/recall/${RecallID}/lista`, _UseMock);

    const _Componentes = {};
    const Me = {
        Init: () => {

            Me.IniciarComponentes();
            Me.BindEvents();
            Me.InitScanStatus();
        },
        BindEvents: () => {

            _Componentes.FileManager.AdicionadoCallBack = Me.OnArquivoAdicionadoParaUpload;

            $('#btnCriarLista').on('click', Me.ProcessarLista);
            $('#MainTabs .nav-link[href="#TabEnvioLista"]').on('click', Me.TabClick);
            $('.js-ocultar-cidades input').on('change', Me.SHCidadesConvocando);
            $('.js-ocultar-percentuais input').on('change', Me.SHPercentuais);
            $('#btnReload').on('click', () => {
                window.location.reload()
            });
            $('.js-btn-convocar').on('click', Me.Convocar);
            $('.js-input-search').on('search', Me.Procurar);
            $('.js-input-search').on('keyup', Me.Procurar);

            _Componentes.Charts.Mapa.OnDblClickCallBack = Me.OnChartMapClick;
        },
        IniciarComponentes: () => {

            _Componentes.FileManager = new FileManagerControl(JSCore, $, {
                UploadPath: APIMediaEndpoint,
                SeletorID: '#DropZoneLista',
                PermiteMultiplos: false,
                AutoProcessar: false,
                UploadConcluidoCallBack: Me.OnListaConcluida
            });

            _Componentes.Charts = {};
            _Componentes.Charts.Mapa = new ChartListaControl(window.TreeMapData);

        },
        OnArquivoAdicionadoParaUpload: (file) => {

            if (!file.name.toLowerCase().endsWith('.xls') && !file.name.toLowerCase().endsWith('.xlsx')) {
                JSCore.Popup.Toast.Alerta(
                    'Apenas tipos de planílhas do Excel é permitido para criação da lista de recall no sistema.',
                    'Formato Inválido');
                return false;
            }

            $('.js-dropzone-wrap, .js-erro-lista-info').slideUp(() => {
                $('#ListaStart').slideDown();
            });

        },
        ProcessarLista: () => {

            _Componentes.FileManager.ProcessarFila();

            $('.js-alerta').fadeOut(() => {
                $('#Loader').fadeIn();
            });
        },
        OnListaConcluida: function (File, ResponseData, Request) {

            if (!ResponseData || !ResponseData.sucesso) {
                Me.ExibirErroProcessamento(File, ResponseData);
                return;
            }

            Me.SolicitarReload(ResponseData.data);
        },
        ExibirErroProcessamento: (file, response) => {

            try {
                const Resposta = response;
                if (Resposta.erro && Resposta.erro.erroCode) {
                    if (Resposta.erro.erroCode === 6 || Resposta.erro.erroCode === 7 || Resposta.erro.erroCode === 10) {
                        JSCore.Popup.Toast.Erro(Resposta.erro.error, 'Informações do Erro');
                    }
                }
            } catch (e) {

            }

            setTimeout(() => {
                $('.js-lista-loader-area').fadeOut(() => {
                    $('.js-dropzone-wrap').fadeIn();
                    $('.js-erro-lista-info').fadeIn();
                    _Componentes.FileManager.Limpar();
                });
            }, 1000)

        },
        SolicitarReload: (Dados) => {

            $('.js-loader-bar').fadeOut(() => {
                $('.js-reload-request').fadeIn();
            });

        },
        TabClick: () => {
            _Componentes.Charts.Mapa.Refresh();
        },
        OnChartMapClick: (params) => {

            if (!params.data) return;
            if (params.data.children) return;

            var UF = params.treeAncestors[1].name;
            var Cidade = params.name;

            var Link = MD5(UF + '_' + Cidade).toUpperCase();
            window.location.hash = `#A${Link}`;

        },
        SHCidadesConvocando: (e) => {
            //=> SH = Show/Hide;

            $('.js-cidade-row', e.currentTarget.closest('td')).not('.js-convocando').toggle(e.currentTarget.checked);
        },
        SHPercentuais: (e) => {
            //=> SH = Show/Hide;
            $('table', e.currentTarget.closest('td')).toggleClass('detalhado', e.currentTarget.checked);
        },
        InitScanStatus: () => {

            if ($('.js-loader-bar')[0].dataset.scanStatus !== '1') return;
            _ScanTimer = setInterval(Me.ScanStatus, 10000);
        },
        ScanStatus: () => {

            const EndPoint = JSCore.API.MapEndPoint(1, `/recall/admin/recall/${RecallID}/lista/status`, _UseMock);

            JSCore.API.Get(EndPoint,
                JSCore.API.Token,
                () => {
                },
                (sucesso, dados) => {

                    if (!sucesso) {
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    if (_ScanTimer) clearInterval(_ScanTimer);

                    if (dados.data.status.valor === 3) {
                        Me.ExibirErroProcessamento();
                        return;
                    }
                    Me.SolicitarReload();

                });

        },
        Convocar: (e) => {

            const UF = e.currentTarget.dataset.uf;
            const Cidade = e.currentTarget.dataset.cidade;

            const EndPoint = JSCore.API.MapEndPoint(1, `/recall/recall/${RecallID}/lista/autorizarconvocacao`, _UseMock);

            JSCore.API.PostJson(EndPoint,
                JSCore.API.Token,
                {
                    uf: UF,
                    cidade: Cidade
                },
                () => {

                    return e.currentTarget;

                },
                (sucesso, dados, exData) => {

                    exData.spin.stop();

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    $(exData).fadeOut(() => {

                        const $Container = $(exData).parent();
                        $(exData).remove();
                        const El = document.createElement('span');
                        El.setAttribute('class', 'badge bg-warning d-inline');
                        El.innerText = 'Convocação Iniciada';

                        $Container.append(El);

                    });
                    console.log(dados.data);
                });

        },
        Procurar: (e) => {

            const value = e.currentTarget.value.toLowerCase();
            const $TDContainer = $(e.currentTarget).closest('.div-options').parent();



            $("table tr", $TDContainer).each(function (index) {


                $row = $(this);

                var id = $('td', $row).eq(1).text().toLowerCase();

                if (id.indexOf(value) != 0) {
                    $(this).hide();
                }
                else {
                    $(this).show();
                }

            });

        }
    };

    // Retorno de Objeto

    const _TabListaControl = {
        Init: Me.Init
    };

    Object.defineProperties(_TabListaControl,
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
                set: (value) => {
                }
            }
        });

    if (AutoInit) {
        Me.Init();
    }

    return _TabListaControl;
}