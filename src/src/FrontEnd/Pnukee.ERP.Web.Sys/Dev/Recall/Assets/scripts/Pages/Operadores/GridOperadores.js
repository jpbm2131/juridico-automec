const GridOperadoresControl = function (JSCore, $, AutoInit = true) {

    //###Eventos
    // operador_alterado => Disparado quando ha alteração de seleção
    //                      E.operador => Contem o operador selecionado

    //xTask: Listar Operadores
    //Task: Procurar Operador
    //Task: Bloquear / Desbloquear
    //Task: Excluir Operador
    //xTask: Inserir Operador
    //xTask: Alterar Operador
    //xTask: Ordenar Operadores

    const _Template = window.Templates.Recall.Operadores.GridOperadores
    let _OperadorSelecionado = null;
    const _$Container = $('#GridOperadores');

    const Me = {
        //#region Init
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $('#GridOperadores tbody td').on('click', Me.OnGridOperadoreClick);
        },
        OnGridOperadoreClick: (e) => {

            $('tr', _$Container).removeClass('selected');

            const $TR = $(e.currentTarget).closest('tr');
            $TR.addClass('selected');

            const $hOperData = $('input[type="hidden"', $TR);

            const Operador = JSON.parse($hOperData.val());
            _OperadorSelecionado = Operador;
            Me.NotificarOperadorSelecionado(Operador);

        },
        NotificarOperadorSelecionado: (Operador) => {
            const E = $.Event('operador_alterado');
            E.operador = Operador;
            $(_GridOperadores).trigger(E);
        },
        //#endregion
        AdicionarOperador: (Operador) => {

            const $Row = $(_Template.GridRow(Operador));
            $('tbody', _$Container).append($Row);

            Me.OrdenarGrid();
            $Row.on('click', Me.OnGridOperadoreClick);

        },
        OrdenarGrid: () => {

            const Tbl = $('table', _$Container)[0];
            let Troca = true;

            while (Troca) {

                Troca = false;

                const Rows = Tbl.rows;
                let RequerTroca = false;

                for (let i = 1; i < (Rows.length - 1); i++) {

                    RequerTroca = false;
                    const x = Rows[i].getElementsByTagName("TD")[0];
                    const y = Rows[i + 1].getElementsByTagName("TD")[0];
                    if (x.innerText.toLowerCase() > y.innerText.toLowerCase()) {
                        Rows[i].parentNode.insertBefore(Rows[i + 1], Rows[i]);
                        Troca = true;
                        break;
                    }
                }


            }
        },
        Selecionar: (Operador) => {
            const $TR = Me.ObterTRPeloOperadorID(Operador.registroID);
            $('tr.selected').removeClass('selected');
            if ($TR.length === 0) {
                console.warn('Foi solicitada a seleção do operador, mas o mesmo não existe no grid', Operador);
                _OperadorSelecionado = null;
                Me.NotificarOperadorSelecionado(_OperadorSelecionado);
                return;
            }
            $TR.addClass('selected');
            _OperadorSelecionado = Operador;
            Me.NotificarOperadorSelecionado(_OperadorSelecionado);
        },
        ObterTRPeloOperadorID: (OperadorID) => {
            return $(`tr[data-registro-id="${OperadorID}"]`);
        },
        AtualizarOperador: (Operador) => {

            const $TR = Me.ObterTRPeloOperadorID(Operador.registroID);
            if ($TR.length === 0) {
                console.warn('Foi solicitada a alteração de um operador não localizado no grid', Operador);
                return;
            }

            const $TD = $('td', $TR).first();

            let PerfilID = 0;
            if (Operador.perfilAssociado) {
                PerfilID = Operador.perfilAssociado.registroID;
            }

            const Hidden = document.createElement('input');
            Hidden.setAttribute('type', 'hidden');
            Hidden.value = JSON.stringify(Operador);

            $TD.html('');
            $TD.text(Operador.nome);
            $TD.append(Hidden);

            $TR[0].dataset.perfilId = PerfilID.toString();
            Me.OrdenarGrid();
        }
    };

    // Retorno de Objeto

    const _GridOperadores = {
        Init: Me.Init,
        AdicionarOperador: Me.AdicionarOperador,
        Selecionar: Me.Selecionar,
        ObterOperadorSelecionado: Me.ObterOperadorSelecionado,
        AtualizarOperador: Me.AtualizarOperador
    };

    Object.defineProperties(_GridOperadores,
        {
            'CurOperador': {
                get: () => {
                    return _OperadorSelecionado;
                }
            }
        });

    if (AutoInit) {
        Me.Init();
    }

    return _GridOperadores;
};
export default GridOperadoresControl;