function __MenuMakerTemplates() {

    const Me = {

        ObterModalImport: () => {
            return `
                        <div id="Modal">
                            <div class="m-3">
                                
                                <textarea class="form-control" id="txtImportJson" rows="10" placeholder="Cole o json do menu aqui"></textarea>
                                <div class="mt-3 text-end">
 
                                   <button class="btn btn-sm btn-primary ladda-button js-spin-button js-btn-import" data-style="zoom-in" type="button">
	                                    <span class="ladda-label">
		                                    <span class="ladda-labbel">
			                                    <i class="fa fa-upload me-2"></i>Importar
		                                    </span>
	                                    </span>
	                                    <span class="ladda-spinner"></span>
                                    </button>

                                </div>
 
                        </div>
            `;
        }

    }
    return {
        ObterModalImport: Me.ObterModalImport
    }
}

window.Templates = window.Templates || {};
window.Templates.MenuMaker = __MenuMakerTemplates();