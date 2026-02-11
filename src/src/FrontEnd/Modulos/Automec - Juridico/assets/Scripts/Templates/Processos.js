function __Juridico() {


    const _Processos = {
        ObterAudienciaGridRow: (Audiencia) => {

            return `
                        <tr data-registro-id="${Audiencia.registroID}">
	                        <td class="js-td-data">
		                        <span>${Audiencia.data.toLocaleDateString('pt-BR')}</span>
	                        </td>
	                        <td class="js-td-hora">
		                        <span>${Audiencia.data.getHours().toString().padStart(2, 0)}:${Audiencia.data.getMinutes().toString().padStart(2, '0')}</span>
	                        </td>
	                        <td class="td-actions">
		                        <div class="d-flex">
			                        <div class="separador"></div>
			                        <div class="action-buttons action-buttons-mini js-row-actions">
				                        <i class="action-button fa-solid fa-pencil js-act-edit js-action-button" data-action="edit" title="Editar"></i>
				                        <i class="action-button fa-solid fa-trash text-danger js-act-delete js-action-button" data-action="delete" title="Excluir"></i>
			                        </div>
		                        </div>
	                        </td>
                        </tr>

                `;

        }
    }

    const _Componentes = {

        NaturezaJuridica: {

            ObterModalNatureza: () => {

                return `

                     <div class="modal-conteudo natureza-juridica">
                         <div class="modal-wrap card mb-0">
                             <div class="data-wrap js-grid">
                                 <div class="js-nj-empty nj-empty d-none" id="EmptyNatJur">
                                     <i class="fa-solid fa-warning"></i>
                                     <p>Nenhuma natureza juríca cadastrada</p>
                                 </div>
                                 <table class="table table-sm d-none" id="NatJurGrid">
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
                                             <button class="ladda-button btn btn-sm btn-primary js-spin-button js-btn-add-nj" data-style="zoom-in">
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
            ObterNaturezaGridRow: (NaturezaJuridica) => {


                return `
                    <tr class="js-grid-tr" data-registro-id="${NaturezaJuridica.registroID}">
                        <td class="td-cor">
                            <div class="js-tag-color-select" data-tag-bg-color="${NaturezaJuridica.tagBgColor}" data-tag-fg-color="${NaturezaJuridica.tagFgColor}"></div>
                        </td>
                        <td class="td-natureza"><span class="js-nj-nome">${NaturezaJuridica.nome}</span></td>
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

        },
        Partes: {
            ObterSwitchPoloEdit: (PoloAtivo) => {

                const GUID = window.JSCore.GUID();
                const CheckFlag = (PoloAtivo) ? 'checked' : '';
                return `
                    <div class="form-check form-switch align-self-center ms-2 js-polo-content">
                        <input type="checkbox" id="${GUID}" class="form-switch form-check-input" ${CheckFlag}>
                        <label class="form-check-label text-nowrap" for="${GUID}">Polo Ativo</label>
                    </div>
                `;
            },
            ObterParteGridRow(Parte, PoloAtivoStrConst, PoloPassivoStrConst) {
                return `
                        <tr data-registro-id="${Parte.registroID}">
                           <td class="js-td-nome"><span>${Parte.nome}</span></td>
                           <td class="js-td-polo td-polo" data-polo-ativo="${(Parte.poloAtivo ? '1' : '0')}"><span>${(Parte.poloAtivo ? PoloAtivoStrConst : PoloPassivoStrConst)}</span></td>
                            <td class="td-actions">
                                <div class="d-flex">
                                    <div class="separador"></div>
                                    <div class="action-buttons action-buttons-mini js-row-actions">
                                        <i class="action-button fa-solid fa-pencil js-act-edit js-action-button" data-action="edit" title="Editar"></i>
                                        <i class="action-button fa-solid fa-trash  text-danger js-act-delete js-action-button" data-action="delete" title="Excluir"></i>
                                    </div>
                                </div>
                            </td>
                        </tr>
                `;
            }
        },
        Pedidos: {
            ObterPedidoGridRow: (Pedido) => {

                return `
                    <tr data-registro-id=${Pedido.registroID}>
                        <td class="js-td-pedido"><span>${Pedido.pedido}</td>
                        <td class="td-actions">
                            <div class="d-flex">
                                <div class="separador"></div>
                                <div class="action-buttons action-buttons-mini js-row-actions">
                                    <i class="action-button fa-solid fa-pencil js-act-edit js-action-button" data-action="edit" title="Editar"></i>
                                    <i class="action-button fa-solid fa-trash  text-danger js-act-delete js-action-button" data-action="delete" title="Excluir"></i>
                                </div>
                            </div>
                        </td>
                    </tr>
                `;

            }
        },
        Unidades: {
            ObterModalUnidades: () => {
                return `
                    <div class="modal-conteudo modal-unidades">
                        <div class="modal-wrap card mb-0">
                            <div class="data-wrap loading">
                                <div class="unidades-empty">
                                    <i class="fa-solid fa-warning"></i>
                                    <p>Nenhuma unidade cadastrada</p>
                                </div>
                                <table class="table table-sm" id="GridUnidades">
                                    <tbody>

                                    </tbody>
                                </table>
                            </div>
                            <div class="card-footer">
                                <div class="form-wrapper">

                                    <div class="row">
                                        <label class="col-3 col-form-label">Unidade: </label>
                                        <div class="col">
                                            <input type="text" class="form-control form-control-sm" id="txtAddUnidadeNome"/>
                                        </div>
                                    </div>


                                    <button class="ladda-button btn btn-sm btn-primary js-spin-button js-btn-add-unidades" data-style="zoom-in">
                                        <i class="fa-solid fa-plus me-2"></i>
                                        Adicionar
                                    </button>

                                </div>
                                 
                            </div>
                        </div>
                    </div>
                `;
            },
            ObterUnidadeGridRow: (Unidade) => {

                return `
                    <tr class="js-grid-tr" data-registro-id="${Unidade.registroID}">
                        <td class="td-nome"><span class="js-unidade-nome">${Unidade.nome}</span></td>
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
        },
        Probabilidade: {

            ObterModalProbabilidade: () => {

                return `

                     <div class="modal-conteudo probabilidade">
                         <div class="modal-wrap card mb-0">
                             <div class="data-wrap js-grid">
                                 <div class="js-prob-empty prob-empty d-none" id="EmpyProb">
                                     <i class="fa-solid fa-warning"></i>
                                     <p>Nenhuma probabilidade cadastrada</p>
                                 </div>
                                 <table class="table table-sm d-none" id="ProbabilidadeGrid">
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
                                             <button class="ladda-button btn btn-sm btn-primary js-spin-button js-btn-add-probabilidade" data-style="zoom-in">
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

            ObterProbabilidadeGridRow: (Resultado) => {


                return `
                    <tr class="js-grid-tr" data-registro-id="${Resultado.registroID}">
                        <td class="td-cor">
                            <div class="js-tag-color-select" data-tag-bg-color="${Resultado.tagBgColor}" data-tag-fg-color="${Resultado.tagFgColor}"></div>
                        </td>
                        <td class="td-probabilidade"><span class="js-prob-nome">${Resultado.nome}</span></td>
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

        },
        Status: {

            ObterModalStatus: () => {

                return `

                     <div class="modal-conteudo status">
                         <div class="modal-wrap card mb-0">
                             <div class="data-wrap js-grid">
                                 <div class="js-status-empty status-empty d-none" id="EmpyStatus">
                                     <i class="fa-solid fa-warning"></i>
                                     <p>Nenhuma status cadastrado</p>
                                 </div>
                                 <table class="table table-sm d-none" id="statusGrid">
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
                                             <button class="ladda-button btn btn-sm btn-primary js-spin-button js-btn-add-status" data-style="zoom-in">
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

            ObterStatusGridRow: (Resultado) => {


                return `
                    <tr class="js-grid-tr" data-registro-id="${Resultado.registroID}">
                        <td class="td-cor">
                            <div class="js-tag-color-select" data-tag-bg-color="${Resultado.tagBgColor}" data-tag-fg-color="${Resultado.tagFgColor}"></div>
                        </td>
                        <td class="td-status"><span class="js-status-nome">${Resultado.nome}</span></td>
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

        },
        Tipos: {

            ObterModalTipos: () => {

                return `

                     <div class="modal-conteudo tipo">
                         <div class="modal-wrap card mb-0">
                             <div class="data-wrap js-grid">
                                 <div class="js-tipo-empty tipo-empty d-none" id="EmpyStatus">
                                     <i class="fa-solid fa-warning"></i>
                                     <p>Nenhuma tipo cadastrado</p>
                                 </div>
                                 <table class="table table-sm d-none" id="tiposGrid">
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

            ObterTiposGridRow: (Resultado) => {


                return `
                    <tr class="js-grid-tr" data-registro-id="${Resultado.registroID}">
                        <td class="td-cor">
                            <div class="js-tag-color-select" data-tag-bg-color="${Resultado.tagBgColor}" data-tag-fg-color="${Resultado.tagFgColor}"></div>
                        </td>
                        <td class="td-tipo"><span class="js-tipo-nome">${Resultado.nome}</span></td>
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

        },
        Resultado: {

            ObterModalResultado: () => {

                return `

                     <div class="modal-conteudo resultado">
                         <div class="modal-wrap card mb-0">
                             <div class="data-wrap js-grid">
                                 <div class="js-resultado-empty resultado-empty d-none" id="EmpyResultado">
                                     <i class="fa-solid fa-warning"></i>
                                     <p>Nenhum resultado processual cadastrado</p>
                                 </div>
                                 <table class="table table-sm d-none" id="ResultadoGrid">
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
                                             <button class="ladda-button btn btn-sm btn-primary js-spin-button js-btn-add-resultado" data-style="zoom-in">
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
            ObterResultadoGridRow: (NaturezaJuridica) => {


                return `
                    <tr class="js-grid-tr" data-registro-id="${NaturezaJuridica.registroID}">
                        <td class="td-cor">
                            <div class="js-tag-color-select" data-tag-bg-color="${NaturezaJuridica.tagBgColor}" data-tag-fg-color="${NaturezaJuridica.tagFgColor}"></div>
                        </td>
                        <td class="td-resultado"><span class="js-resultado-nome">${NaturezaJuridica.nome}</span></td>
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
        Processos: _Processos,
        Componentes: _Componentes
    }

    return Scope;

}

window.Templates = window.Templates || {};
window.Templates.Juridico = window.Templates.Juridico || {};
window.Templates.Juridico.Processos = __Juridico().Processos;
window.Templates.Juridico.Componentes = __Juridico().Componentes;