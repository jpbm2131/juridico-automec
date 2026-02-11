class CK5UploadAdapter {
    constructor(loader, EndPoint, Token, SendParam) {
        // instancia do CKEditor FileLoader.
        this.loader = loader;

        // URL para envio do arquivo
        this.url = EndPoint;
        this.Token = Token;
        this.SendParam = SendParam;
    }

    // Inicia o processo de Upload.
    upload() {
        return new Promise((resolve, reject) => {
            this.loader.file.then(Arquivo => {

                this._initRequest();
                this._initListeners(resolve, reject);
                this._sendRequest(Arquivo);

            });

        });
    }

    // Aborta o processo de upload.
    abort() {
        if (this.xhr) {
            this.xhr.abort();
        }
    }

    // Implementação do XMLHttpRequest.
    _initRequest() {
        const xhr = this.xhr = new XMLHttpRequest();

        xhr.open('POST', this.url, true);
        xhr.setRequestHeader('Authorization', `token ${this.Token}`);
        xhr.responseType = 'json';
    }

    // Inicaliza os listeners do XMLHttpRequest.
    _initListeners(resolve, reject) {
        const xhr = this.xhr;
        const loader = this.loader;
        const genericErrorText = `Não foi possível enviar o arquivo:${` ${loader.file.name}.`}`;

        xhr.addEventListener('error', () => reject(genericErrorText));
        xhr.addEventListener('abort', () => reject());
        xhr.addEventListener('load', () => {

            const response = xhr.response;

            if (response) {

                if (JSCore.IsDebugMode) {


                    const spacing = '5px';

                    const BG = (response.error) ? 'red' : 'green';
                    const MSG = (response.error) ? 'Requisição Ocorrida Com Erro' : 'Requisição Ocorrida com Sucesso';
                    const styles = `padding: ${spacing}; background-color: ${BG}; color: white;`;

                    console.log(`%c${MSG}`, styles, response);
                }

                if (response.error) {
                    return reject(response.error ? response.error.message : genericErrorText);
                }

            }

            // Se o upload for bem sucedido, resolve a promisse de upload com o conte
            // com a url apontando para a imagem no servidor.
            resolve({
                default: response.data.downloadEndpoint
            });
        });

        if (xhr.upload) {
            xhr.upload.addEventListener('progress', evt => {
                if (evt.lengthComputable) {
                    loader.uploadTotal = evt.total;
                    loader.uploaded = evt.loaded;
                }
            });
        }
    }

    // Pparapara os dados para envio da request.
    _sendRequest(Arquivo) {
        const data = new FormData();

        data.append('Arquivo', Arquivo);

        console.log('Requisitando: ', this.url);
        this.xhr.send(data);
    }
}