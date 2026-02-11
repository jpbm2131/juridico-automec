function __Juridico() {


    const _Index = {
        ObterRowDetalhesWrap: (ColSpan, registroID) => {

            return `
                        <tr class="grid-details-row js-grid-details-row" data-registro-id="${registroID}">
	                        <td colspan=${ColSpan}>
		                        <div class="grid-details-row-content js-grid-details-row-content">
                  
                                </div>
	                        </td>
                        </tr>
                `;

        },
        ObterDetalhesDoProcesso: (Processo) => {

            const Partes = Processo.partes.reduce((ac, o) => {

                const Polo = (o.poloPassivo) ? 'Passivo' : 'Ativo';
                ac += `<p><span class="polo-${Polo.toLowerCase()}" title="Polo ${Polo}">${Polo.substring(0, 1)}</span> ${o.nome}</p>`;
                return ac;

            }, '');

            const Pedidos = (Processo.pedidos) ? Processo.pedidos.reduce((ac, o) => {

                ac += `<p>${o.pedido}</p>`;
                return ac;

            }, '') : 'Não Informado';

            const Audiencias = (Processo.audiencias) ? Processo.audiencias.reduce((ac, o) => {

                const Dt = new Date(Date.parse(o.data));
                const sDt =
                    (`00${Dt.getMonth() + 1}`).slice(-2) + '/' +
                    (`00${Dt.getDate()}`).slice(-2) + '/' +
                    Dt.getFullYear() + ' ' +
                    (`00${Dt.getHours()}`).slice(-2) + ':' +
                    (`00${Dt.getMinutes()}`).slice(-2);

                ac += `<p>${sDt}</p>`;
                return ac;

            }, '') : 'Não Informado';

            const Arquivos = (Processo.arquivos)
                ? Processo.arquivos.reduce((ac, o) => {
                    if (ac === '') {
                        return '<i class="fa-light fa-files me-1"></i>1 Arquivo anexado';
                    } else {
                        return '<i class="fa-light fa-files me-1"></i>' + Processo.arquivos.length + ' Arquivos anexados';
                    }
                }, '') : 'Nenhum arquivo anexado';

            function Nullable(arg) {
                if (!arg || arg.toString().length === 0) {
                    return 'Não Informado';
                }
                return arg;
            }

            return `

                     <div class="row">
                            <div class="col">
                        
                                <div class="row">
                                    <div class="col-3 campo">
                                        Partes:
                                    </div>
                                    <div class="col">
                                        ${Partes}
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-3 campo">
                                        Pedidos:
                                    </div>
                                    <div class="col">
                                       ${Pedidos}
                                    </div>
                                </div>
                                    
                                <div class="row">
                                    <div class="col-3 campo">
                                        Vara:
                                    </div>
                                    <div class="col">
                                        ${Nullable(Processo.vara)}
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-3 campo">
                                        Audiências:
                                    </div>
                                    <div class="col">
                                       ${Audiencias}
                                    </div>
                                </div>
                              
                            </div>
                            <div class="col">
                       
                                <div class="row">
                                    <div class="col-3 campo">
                                        Unidade:
                                    </div>
                                    <div class="col">
                                        ${(Processo.unidade) ? Nullable(Processo.unidade.nome) : Nullable()}
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-3 campo">
                                        Gerente:
                                    </div>
                                    <div class="col">
                                         ${Nullable(Processo.gerente)}
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-3 campo">
                                        Departamento:
                                    </div>
                                    <div class="col">
                                         ${Nullable(Processo.departamento)}
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-3 campo">
                                        Função Exercida:
                                    </div>
                                    <div class="col">
                                         ${Nullable(Processo.funcaoExercida)}
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-3 campo">
                                        Arquivos:
                                    </div>
                                    <div class="col">
                                        ${Arquivos}
                                    </div>
                                </div>
                            </div>
                        </div>
                        <hr class="mx-4" />
                        <div class="row mx-2">

                                <div class="col-1 campo">
                                    Motivo:
                                </div>
                                <div class="col">
                                 ${Nullable(Processo.motivo)}
                                </div>
                        
                        </div>

            `;


        }

    }


    const Scope = {
        Index: _Index,
    }

    return Scope;

}

window.Templates = window.Templates || {};
window.Templates.Juridico = window.Templates.Juridico || {};
window.Templates.Juridico.Index = __Juridico().Index;