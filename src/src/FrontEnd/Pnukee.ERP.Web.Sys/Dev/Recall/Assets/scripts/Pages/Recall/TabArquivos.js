const TabArquivosControl = function (JSCore, $, RecallID, AutoInit = true) {

    //_Componentes.FileManager.ObterUploads().map(x => x.arquivoCode, [])
    const _ArquivoEndPoint = `/recall/recall/${RecallID}/arquivo`;
    const APIMediaEndpoint = JSCore.API.MapEndPoint(1, _ArquivoEndPoint);
    const _Componentes = {};

    const Me = {
        Init: () => {

            Me.IniciarComponentes();
            Me.BindEvents();

        },
        BindEvents: () => {
        },
        IniciarComponentes: () => {
            _Componentes.FileManager = new FileManagerControl(JSCore, $,
                {
                    UploadPath: APIMediaEndpoint,
                    DownloadPath: Me.ObterDownloadPath,
                    TabelaDownloads: '#tblDownloads'
                });
        },
        ObterDownloadPath: (Arquivo) => {
            return _ArquivoEndPoint + '/' + Arquivo.registroID;
        }
    };

    // Retorno de Objeto

    const _TabArquivos = {
        Init: Me.Init
    };

    Object.defineProperties(_TabArquivos,
        {
            'Componentes': {
                get: () => {
                    return _Componentes;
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

    return _TabArquivos;
}