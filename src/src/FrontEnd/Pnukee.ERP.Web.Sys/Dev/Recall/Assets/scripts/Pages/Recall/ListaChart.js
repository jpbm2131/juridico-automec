function ChartListaControl(Dados) {

    let _OnDblClick;
    let _Chart = {
        resize: () => {
            //Fake Function;
        }
    };

    function InitEchart() {


        const ChartInstance = echarts.init($('#ListaChart')[0]);

        const DataChart = Dados;

        DataChart.series[0].roam = 'move';
        ChartInstance.setOption(DataChart);

        window.addEventListener('resize', function () {
            ChartInstance.resize();
        });

        ChartInstance.on('dblclick',
            (params) => {
                if (_OnDblClick && typeof _OnDblClick === 'function') {
                    _OnDblClick(params);
                }
            });

        return ChartInstance;
    }

    if (!Dados) {
        console.warn("Os dados de geração de gráficos da lista não foi definido");
    } else {
        _Chart = InitEchart();
    }


    const RetObjeto = {
        Refresh: _Chart.resize
    };

    Object.defineProperties(RetObjeto,
        {
            'OnDblClickCallBack': {
                get: () => {
                    return _OnDblClick;
                },
                set: (value) => {
                    _OnDblClick = value;
                }
            }
        });

    return RetObjeto;

}