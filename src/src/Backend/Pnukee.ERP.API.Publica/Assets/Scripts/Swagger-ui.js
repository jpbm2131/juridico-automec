const SwaggerUIControl = function ($, AutoInit = true) {

    const Me = {
        Init: () => {

            Me.BindEvents();

        },
        BindEvents: () => { },
        SimplificarResponse: () => {
            $('.response-controls').hide(0);
            $('.model-example>.tab').hide(0);
            $('.response-col_description__inner p').css('margin', '0');
        }
    };

    // Retorno de Objeto

    const _Swagger_ui = {
        Init: Me.Init,
        SimplificarResponse: Me.SimplificarResponse
    };

    Object.defineProperties(_Swagger_ui,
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

    return _Swagger_ui;
}
$().ready(() => {

    window.SwaggerUICnt = new SwaggerUIControl(window.jQuery);
});

const TestePlugin = () => ({
    wrapComponents: {
        responses: (Responses, { React }) => (props) => {
            return React.createElement("div",
                null,
                React.createElement(Responses, props),
                React.createElement("iframe",
                    {
                        src:
                            "https://docs.cloudmersive.com", // `props.path` and `props.method` are available here so you can identify the operation
                        width: "100%",
                        height: "300px"
                    })
            );
        }
    }
});
const SimplificarResponsePlugin = () => ({
    wrapComponents: {
        responses: (Responses, { React }) => (props) => {
            window.SwaggerUICnt.SimplificarResponse();
            return React.createElement("div",
                null,
                React.createElement(Responses, props)
            );

        }
    }
})