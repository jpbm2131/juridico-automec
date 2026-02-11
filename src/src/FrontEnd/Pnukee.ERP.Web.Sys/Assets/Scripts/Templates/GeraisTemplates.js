function __Gerais() {

    const Me = {

        ObterChatBullet: (BulletQuant) => {
            return `<span class="badge bg-danger position-absolute top-0 end-0 translate-middle-top zindex-1 rounded-pill mt-1 me-1 js-chatmonitor-badge">${BulletQuant}</span>`;
        },
        ObterDropZoneTemplate: (File) => {
            return `
                  <div>
                    <div class="row js-file-row file-row opacity-50">
                      
                      <div class="col-1">
                          <span class="preview"><img data-dz-thumbnail /></span>
                      </div>
                      <div class="col">
                          <div>
                              <p class="name mb-0" data-dz-name></p>
                              <p class="size mb-0" data-dz-size></p>
                          </div>
                          <strong class="error text-danger d-none" data-dz-errormessage></strong>
                      </div>
                      <div class="col-3 text-end">
                          <a href="#" class="js-dz-remove-link d-none">Remover</a>
                      </div>

                    </div>
                    <div class="progresso-upload">
                 </div>
            `;
        }


    }
    return {
        ObterChatBullet: Me.ObterChatBullet,
        ObterDropZoneTemplate: Me.ObterDropZoneTemplate
    }
}

window.Templates = new __Gerais();
