const RecallListControl = function (JSCore, $, AutoInit = true) {

    const Me = {
        Init: () => {

            Me.BindEvents();

        },
        BindEvents: () => {
            $('.js-grid-row').click((e) => {
                window.location.href = '/recall/recall?rid=' + e.currentTarget.dataset.registroId;
            });
        }
    };

    // Retorno de Objeto

    const _RecallList = {
        Init: Me.Init
    };

    if (AutoInit) {
        Me.Init();
    }

    return _RecallList;
}
JSCore.Pronto((JSCore, $) => {

    window.RecallList = new RecallListControl(JSCore, $);

});