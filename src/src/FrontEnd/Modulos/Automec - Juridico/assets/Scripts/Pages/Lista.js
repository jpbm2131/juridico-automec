const ListaControl = function (JSCore, $, AutoInit = true) {

    const Me = {
        Init: () => {

            Me.BindEvents();

        },
        BindEvents: () => {
            $('.js-item-row').on('click', Me.ExpandRow);
            $('.tbl-main input').on('keyup', Me.onFilter);
        },
        ExpandRow: (e) => {


            if ($(e.target).hasClass('js-link')) {
                window.location.href = '/juridico/addproc';
                return;
            }

            $('.row-selected').removeClass('row-selected');

            if ($('.js-details-row-expanded div').length > 0) {
                $('.js-details-row-expanded div').slideUp(() => {
                    $(e.currentTarget).next().find('div').slideDown(() => {
                        $('.js-details-row-expanded').removeClass('js-details-row-expanded');
                        $(e.currentTarget).next().addClass('js-details-row-expanded details-row-expanded');
                    });
                });
            } else {
                $(e.currentTarget).next().find('div').show(() => {
                    $(e.currentTarget).next().addClass('js-details-row-expanded details-row-expanded');
                });
            }

            $(e.currentTarget).addClass('row-selected');
        },
        onFilter: (e) => {

            const Input = e.currentTarget;

            var curr = Input.value.toLowerCase();

            //if (curr.length === 0) {
            //    return;
            //}

            //const NTN = parseInt($(Input).closest('th')[0].dataset.ntn);

            $('.tbl-main > tbody > tr').filter(function () {
                if ($(this).hasClass('js-details-row')) {
                    return;
                };
                $(this).toggle($(this).text().toLowerCase().indexOf(curr) > -1);
            });

            //$(".tbl-main tr").eq(NTN).each(function () {
            //    if (curr.indexOf($(this).text().substr(0, 1)) != -1) {  //Check if first letter exists in the drop down value
            //        $(this).parent().show();

            //    } else {
            //        $(this).parent().hide();
            //    }
            //});

        }
    };

    // Retorno de Objeto

    const _Lista = {
        Init: Me.Init
    };


    if (AutoInit) {
        Me.Init();
    }

    return _Lista;
}
JSCore.Pronto((JSCore, $) => {

    window.Lista = new ListaControl(JSCore, $);

});