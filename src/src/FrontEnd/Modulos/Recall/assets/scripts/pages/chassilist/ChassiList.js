const ChassiListControl = function (JSCore, $, AutoInit = true) {

    const Me = {
        Init: () => {

            Me.BindEvents();

        },
        BindEvents: () => { }
    };

    // Retorno de Objeto

    const _ChassiList = {
        Init: Me.Init
    };

    if (AutoInit) {
        Me.Init();
    }

    return _ChassiList;
}
JSCore.Pronto((JSCore, $) => {

    window.ChassiList = new ChassiListControl(JSCore, $);

});