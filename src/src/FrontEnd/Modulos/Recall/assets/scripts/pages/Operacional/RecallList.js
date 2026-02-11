const RecallListControl = function (JSCore, $, AutoInit = true) {

    const Me = {
        Init: () => {

            Me.BindEvents();

        },
        BindEvents: () => {
            $('.js-grid-row').click((e) => {
                window.location.href = '/recall/chassilist?rid=' + e.currentTarget.dataset.registroId;
            });
        }
    };

    // Retorno de Objeto

    const _RecallList = {
        Init: Me.Init
    };

    Object.defineProperties(_RecallList,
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

    return _RecallList;
}
JSCore.Pronto((JSCore, $) => {

    window.RecallList = new RecallListControl(JSCore, $);

});