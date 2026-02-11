const RecallsControl = function (JSCore, $, AutoInit = true) {

    const Me = {
        Init: () => {

            Me.BindEvents();
        },
        BindEvents: () => {

            $('#btnAdd').on('click', () => { window.location.href = '/recall/cadastro' });

        }
    };

    // Retorno de Objeto

    const _Recalls = {
        Init: Me.Init
    };

    Object.defineProperties(_Recalls,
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

    return _Recalls;
}
JSCore.Pronto((JSCore, $) => {

    window.Recalls = new RecallsControl(JSCore, $);

});