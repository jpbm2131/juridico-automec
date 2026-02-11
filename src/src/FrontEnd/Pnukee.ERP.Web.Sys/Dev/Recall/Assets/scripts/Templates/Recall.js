function __Recall() {

    const _Componentes = {

        Tipos: {

            ObterModalTipos: () => {

                return `

                     <div class="modal-conteudo tipos">
                         <div class="modal-wrap card mb-0">
                             <div class="data-wrap js-grid">
                                 <div class="js-tipo-empty nj-empty d-none" id="EmptyTipo">
                                     <i class="fa-solid fa-warning"></i>
                                     <p>Nenhum tipo de recall cadastrado</p>
                                 </div>
                                 <table class="table table-sm d-none" id="TipoGrid">
                                     <tbody>

                                     </tbody>
                                 </table>
                             </div>
                             <div class="card-footer">
                                 <table class="table table-sm">
                                     <tr>
                                         <td class="td-cor">
                                             <div class="js-tag-color-select js-add-tag-color-select"></div>
                                         </td>
                                         <td>
                                             <input type="text" class="form-control form-control-sm" id="txtAddNJNome"/>
                                         </td>
                                         <td class="td-actions">
                                             <button class="ladda-button btn btn-sm btn-primary js-spin-button js-btn-add-tipo" data-style="zoom-in">
                                                 <i class="fa-solid fa-plus me-2"></i>
                                                 Adicionar
                                             </button>
                                         </td>
                                     </tr>
                                 </table>
                             </div>
                         </div>
                     </div>

                `;

            },
            ObterTiposGridRow: (TipoDeRecall) => {


                return `
                    <tr class="js-grid-tr" data-registro-id="${TipoDeRecall.registroID}">
                        <td class="td-cor">
                            <div class="js-tag-color-select" data-tag-bg-color="${TipoDeRecall.tagBgColor}" data-tag-fg-color="${TipoDeRecall.tagFgColor}"></div>
                        </td>
                        <td class="td-tipo"><span class="js-tipo-nome">${TipoDeRecall.nome}</span></td>
                        <td class="td-actions">
                            <div class="d-flex">
                                <div class="separador"></div>
                                <div class="action-buttons">
                                    <i class="action-button fa-solid fa-pencil js-act-edit" data-action="editar" title="Editar"></i>
                                    <i class="action-button fa-solid fa-trash  text-danger js-act-delete" data-action="excluir" title="Excluir"></i>
                                </div>
                            </div>
                        </td>
                    </tr>
                `;

            }

        }
    }

    const Scope = {
        Componentes: _Componentes
    }

    return Scope;

}

window.Templates = window.Templates || {};
window.Templates.Recall = window.Templates.Recall || {};
window.Templates.Recall.Componentes = __Recall().Componentes;