const CadastroControl = function (JSCore, $, AutoInit = true) {

    const Me = {
        Init: () => {

            Me.BindEvents();
            Me.InitCkEditors();

        },
        BindEvents: () => {

        },
        InitCkEditors: () => {

            window.ClassicEditor.create(document.querySelector('#txtInstrucoesTecnicas'), Me.ObterEditorConfigs
            ).catch(error => {
                console.error(error);
            });

            window.ClassicEditor.create(document.querySelector('#txtInstrucoesConvocacao'), Me.ObterEditorConfigs
            ).catch(error => {
                console.error(error);
            });
        },
        ObterEditorConfigs: () => {
            return {
                language: 'pt-br',
                removePlugins: ['MediaEmbed'],
                heading: {
                    options: [
                        { model: 'paragraph', title: 'Parágrafo', class: 'ck-heading_paragraph' },
                        { model: 'heading1', view: 'h1', title: 'Título 1', class: 'ck-heading_heading1' },
                        { model: 'heading2', view: 'h2', title: 'Título 2', class: 'ck-heading_heading2' },
                        { model: 'heading3', view: 'h3', title: 'Título 3', class: 'ck-heading_heading3' },
                        { model: 'heading4', view: 'h4', title: 'Título 4', class: 'ck-heading_heading4' },
                        { model: 'heading5', view: 'h5', title: 'Título 5', class: 'ck-heading_heading5' },
                        { model: 'heading6', view: 'h6', title: 'Título 6', class: 'ck-heading_heading6' }
                    ]
                }
            }
        }
    };

    // Retorno de Objeto

    const _Cadastro = {
        Init: Me.Init
    };

    Object.defineProperties(_Cadastro,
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

    return _Cadastro;
}
JSCore.Pronto((JSCore, $) => {

    window.Cadastro = new CadastroControl(JSCore, $);

});