function __Juridico() {

    const _Perfis = {
        ModalNovoPerfil: () => {
            return `
            <div  class="modal-novo-perfil">
                <div class="p-3">
                    <div class="row mb-0"">
                        <label class="col-xl-3 col-xxl-2 col-form-label" for="txtPerfilNome">Nome:</label>
                        <div class="col">
                            <div class="input-group p-0">
                                <input class="form-control" id="txtPerfilNome" type="text">
                                <button class="btn btn-primary disabled ladda-button js-spin-button" data-style="zoom-in" type="button" id="btnSalvarPerfil">
                                    <i class="fa-regular fa-floppy-disk me-2"></i></i>Salvar
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            `;
        },
        NovoPerfil: (Perfil) => {

            const Permissoes = Perfil.permissoes ?? [];
            return `
                <tr data-admin="0" data-registro-id="${Perfil.registroID}">
	                <td class="js-perfil-nome"><span>${Perfil.nome}</span>
		                <input type="hidden" value="${Permissoes.join(',')}">
		                <input class="form-control form-control-sm d-none" required="required" type="text" value="${Perfil.nome}"> </td>
	                <td>
		                <div class="action-buttons action-buttons-sz-normal js-act-edit"><i class="action-button fa-solid fa-pencil js-action-button js-act-edit" data-action="edit" title="Editar"></i><i class="action-button fa-solid fa-trash-xmark text-danger js-action-button js-act-delete" data-action="delete" title="Excluir"></i></div>
		                <div class="action-buttons action-buttons-sz-normal d-none js-act-editing"><i class="action-button fa-solid fa-check text-success js-action-button js-act-confirm" data-action="confirm" title="Confirmar"></i><i class="action-button fa-sharp fa-solid fa-circle-xmark text-danger js-action-button js-act-cancel" data-action="cancel" title="Cancelar"></i></div>
	                </td>
                </tr>
            `;
        },
        ConfirmarExclusao: (Perfil) => {

            return `Deseja realmente excluir o perfil <strong>${Perfil.nome}</strong><br><div class="alert alert-warning confirm-alert"><h6>Atenção:</h6>Os operadores que estiverem associados a este perfil, <strong>não terão</strong> suas permissões revogadas.</div>`

        }

    }
    const _GridOperadores = {
        GridRow: (Operador) => {

            let PerfilID = 0;
            if (Operador.perfilAssociado) {
                PerfilID = Operador.perfilAssociado.registroID;
            }

            const Hidden = document.createElement('input');
            Hidden.setAttribute('type', 'hidden');
            Hidden.value = JSON.stringify(Operador);

            return `
            <tr data-perfil-id="${PerfilID}" data-registro-id="${Operador.registroID}">
                <td class="text-start">${Operador.nome}
                    ${Hidden.outerHTML}
                </td>
            </tr>
            `
        }
    }

    return {
        Perfis: _Perfis,
        GridOperadores: _GridOperadores
    };

}

window.Templates = window.Templates || {};
window.Templates.Juridico = window.Templates.Juridico || {};
window.Templates.Juridico.Operadores = __Juridico();