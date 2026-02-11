function __Chassi() {

    const _FoneMgr = {
        ModalDeStatus: (OptionsDeStatus, Invalidar) => {

            let Opts = '';

            OptionsDeStatus = OptionsDeStatus || [];
            OptionsDeStatus.forEach((o) => {
                Opts += `<option value="${o.status}">${o.Nome}</option>`;
            });

            return `
                <div id="VFormModal">
                    <div class="card mb-0">
                        <div class="card-body">
                            <div class="row mb-3">
                                <label class="col-3 col-form-label" for="cmbMotivoStatus">Resultado:</label>
                                <div class="col">
                                    <select required class="form-control form-select js-canal-status" id="cmbMotivoStatus">
                                        <option data-nulloption="true">Selecione</option>
                                        ${Opts}
                                    </select>
                                </div>
                            </div>
                            <div class="js-extra-form"></div>
                        </div>
                        <div class="card-footer d-sm-flex justify-content-sm-between align-items-sm-center">
	                        <div class="text-danger js-demorado d-none">
                                <div class="spinner-border me-2" role="status"></div>
		                        <span>Efetuando buscas. Este processo pode demorar até 1 minuto. Aguarde...</span>
	                        </div>
                            <div></div>
                            <button class="btn btn-sm btn-${((Invalidar) ? 'danger' : 'success')} ladda-button js-spin-button" data-style="zoom-in" type="button" data-action="${((Invalidar) ? 'Invalidar' : 'Confirmar')}" id="btnAlterarStatus">
                                <i class="fa-solid ${((Invalidar) ? 'fa-phone-slash me-2' : 'fa-check')} me-2"></i>${((Invalidar) ? 'Invalidar' : 'Confirmar')}
                            </button>

                        </div>

         
                    </div>
                </div>
            `;

        },
        Status: {
            Padrao: (Requerido = true) => {

                let RequeridoCss = 'required';
                if (!Requerido) {
                    RequeridoCss = '';
                }

                return `
                    <div class="row">
                        <label class="col-3 col-form-label" for="txtDetalhesStatus">Detalhes do contato:</label>
                        <div class="col">
                            <textarea ${RequeridoCss} class="form-control" id="txtDetalhesStatus" placeholder="Descreva o resumo do contato" rows="8"></textarea>
                        </div>
                    </div>`
            },
            _1_Status: () => {
                //Indicaçao
                return `                    
                    <div class="row mb-3 js-indicacao">
                        <label class="col-3 col-form-label" for="txtTelefoneIndicado">Telefone:</label>
                        <div class="col-3">
                            <input required class="form-control" id="txtTelefoneIndicado" placeholder="Telefone indicado" type="text"></input>
                        </div>
                        <label class="col-1 col-form-label" for="txtNomeIndicado">Nome:</label>
                        <div class="col">
                            <input class="form-control" id="txtNomeIndicado" placeholder="Em branco para dicionar ao contato atual" type="text"></input>
                        </div>
                    </div>
                `;
            },
            _2_Status: () => {
                //Agendar
                return `
                    <div class="row">
                        <label class="col-3 col-form-label" for="txtTelefoneIndicado">Agendamento:</label>
                        <div class="col">
                            <div class="card d-inline-block datapicker-card">
                                <div class="form-control-datepicker datepicker-inline w-100" id="AgendamentDataPicker" data-date="01/25/2020"></div>
                            </div>
                        </div>
                    </div>
                `;
            },
            _3_Status: () => _FoneMgr.Status.Padrao(), //<= Retornar Ligação,
            _4_Status: () => _FoneMgr.Status.Padrao(), //<= RECALL_EFETUADO_INTERNO,
            _5_Status: () => {
                //RECALL_EFETUADO_EXTERNO,
                return `
                    <div class="row mb-3">
                        <label class="col-3 col-form-label" for="txtConcessionaria">Concessionária:</label>
                        <div class="col">
                            <input type="text" required class="form-control" id="txtConcessionaria" placeholder="Informe a concessionária onde foi feito o recall">
                        </div>
                    </div>
                    <div class="row mb-3">
                        <label class="col-3 col-form-label" for="txtCidade">Cidade:</label>
                        <div class="col">
                            <input type="text" required class="form-control" id="txtCidade" placeholder="Informe a cidade onde foi feito o recall">
                        </div>
                    </div>
                    <div class="row">
                        <label class="col-3 col-form-label" for="txtDetalhesStatus">Detalhes do contato:</label>
                        <div class="col">
                            <textarea class="form-control" id="txtDetalhesStatus" placeholder="Descreva o resumo do contato" rows="4"></textarea>
                        </div>
                    </div>
                `;
            },
            _6_Status: () => _FoneMgr.Status.Padrao(), //<= SEM_INTERESSE_PROPRIETARIO,
            _7_Status: () => _FoneMgr.Status.Padrao(), //<= VEICULO_FORA_CIRCULACAO,
            _8_Status: () => _FoneMgr.Status.Padrao(), //<= VEICULO_FORA_CIRCULACAO,
            _51_Status: () => _FoneMgr.Status.Padrao(), //<= TELEFONE_INVALIDO,
            _52_Status: () => _FoneMgr.Status.Padrao(), //<= SEM_CONTATO,
            _53_Status: () => _FoneMgr.Status.Padrao(false), //<= NAO_PROPRIETARIO,
        }
    }
    const _ContatoMgr = {
        ObterHistoricoRow: (Telefone, Historico) => {
            return `
            <tr>
                <td class="fw-semibold">${Telefone}</td>
                <td>
                    <span class="badge badge-hist-status-${Historico.status.valor}">${PageInfo.histContatosMap(Historico.status)}</span>
                </td>
                <td>${new Date(Historico.data).format()}</td>
                <td>${Historico.operador.nome}</td>
                <td>${Historico.detalhes}</td>
            </tr>
            `;
        },
        ObterCompCanal: (Canal) => {
            return `
                        <div class="js-fone-container telefone" data-registro-id="${Canal.registroID}">
                            <span>${Canal.telefone}</span>
                            <div class="action-buttons action-buttons-sz-mini">
                                <i class="action-button fa-solid fa-check text-success js-action-button js-act-confirm" data-action="confirm" title="Confirmar"></i>
                                <i class="action-button fa fa-times text-danger js-action-button js-act-invalidar" data-action="invalidar" title="Invalidar"></i>
                            </div>
                        </div>
            `;
        },
        ObterCompCanais: (Canais) => {

            let sCanais = `       <div class="row">
                                        <div class="col offset-2 d-flex">`;

            for (const Canal of Canais) {
                sCanais += _ContatoMgr.ObterCompCanal(Canal);
            }

            sCanais += `                </div>
                                </div>`
            return sCanais;

        },
        ObterNovoCompContato: (ContatoInfo, IgnorarBtnPesquisa = false) => {

            let BtnPesquisa = `
                    <div class="card-footer text-end">
                        <button class="btn btn-sm btn-primary ladda-button js-spin-button js-btn-pesquisa" data-style="zoom-in" type="button">
                            <span class="ladda-label">
                                <i class="fa-solid fa-user-magnifying-glass me-2"></i>Atualizar Proprietário
                            </span>
                            <span class="ladda-spinner"></span>
                        </button>
                    </div>
            `;

            if (IgnorarBtnPesquisa) {
                BtnPesquisa = '';
            }
            return `
                     <div class="card c-contato-info js-contato-info card-collapsed" data-registro-id="${ContatoInfo.registroID}">
                        <div class="card-header d-flex align-items-center">
                            <h6 class="mb-0">
                                <i class="fa-solid fa-phone me-2"></i>Dados da Convocação
                            </h6>
                            <div class="d-inline-flex ms-auto">
                                <a class="text-body" data-card-action="collapse">
                                    <i class="ph-caret-down"></i>
                                </a>
                            </div>
                        </div>
                        <div class="collapse" style="">
                            <div class="card-body">
                                <div class="row mb-3 js-nome-proprietario">
                                    <label class="col-2 col-form-label" for="txtNome_${ContatoInfo.registroID}">Possível Proprietário:</label>
                                    <div class="col">
                                        <input class="form-control" id="txtNome_${ContatoInfo.registroID}" type="text" value="${ContatoInfo.nome}">
                                        </div>
                                    </div>
                                    ${_ContatoMgr.ObterCompCanais(ContatoInfo.contatos)}
                                </div>
                                <table class="table js-tbl-hist-canais table-striped table-hover table-borderless d-none">
                                    <thead>
                                        <tr>
                                            <th>Telefone</th>
                                            <th>Status</th>
                                            <th>Data</th>
                                            <th>Operador</th>
                                            <th>Detalhes</th>
                                        </tr>
                                    </thead>
                                    <tbody></tbody>
                                </table>
                                ${BtnPesquisa} 
                            </div>
                        </div>            
            `;

        }
    }
    const _AgendamentoMgr = {
        ModalConfAgendamento: () => {
            return `
                <div id="VFormModal">
                    <div class="card mb-0">
                        <div class="card-body">
                            <div class="row mb-3">
                                <label class="col-5 col-form-label">Ordem de Serviço:</label>
                                <div class="col">
                                      <input type="text" required class="form-control" id="txtOS"/>
                                </div>
                            </div>
                              <div class="row mb-3">
                                <label class="col-5 col-form-label" for="cmbMotivoStatus">Valor:</label>
                                <div class="col">
                                      <input type="text" required class="form-control" id="txtOSValor"/>
                                </div>
                            </div>
                        </div>
                        <div class="card-footer text-end">
                            <button class="btn btn-sm btn-primary ladda-button js-spin-button" data-style="zoom-in" type="button" data-action="Confirmar" id="btnConfirmaAgendamento">
                                <i class="fa-solid fa-check me-2"></i>Confirmar Recall
                            </button>
                        </div>
                    </div>
                </div>
            `;
        },
        ModalInvalidarAgendamento: () => {
            return `
                <div id="VFormModal">
                    <div class="card mb-0">
                        <div class="card-body">
                            <div class="row mb-3">
                                <label class="col-3 col-form-label" for="cmbAgendamentoAction">Resultado:</label>
                                <div class="col">
                                    <select required class="form-control form-select js-canal-status" id="cmbAgendamentoAction">
                                        <option data-nulloption="true">Selecione</option>
                                        <option value="1">Reagendar</option>
                                        <option value="2">Cancelar Recall</option>
                                    </select>
                                </div>
                            </div>
                              <div class="row mb-3 d-none js-invagend-params-row" id="Params1">
                                <label class="col-3 col-form-label" for="AgendamentDataPicker">Data:</label>
                                <div class="col">
                                    <div class="card d-inline-block datapicker-card w-100">
                                        <div class="form-control-datepicker datepicker-inline w-100" id="AgendamentDataPicker" data-date="01/25/2020"></div>
                                    </div>
                                </div>
                            </div>
                            <div class="row mb-3 d-none js-invagend-params-row" id="Params2">
                                <label class="col-3 col-form-label" for="txtObs">Motivo:</label>
                                <div class="col">
                                    <textarea rows="5" required class="form-control" id="txtObs"></textarea>
                                </div>
                            </div>
                        </div>
                        <div class="card-footer text-end">
                            <button class="btn btn-sm btn-primary ladda-button js-spin-button" data-style="zoom-in" type="button" data-action="Invalidar" id="btnInvalidarAgendamento">
                                <i class="fa-solid fa-cancel me-2"></i>Invalidar
                            </button>
                        </div>
                    </div>
                </div>
            `;
        }
    }
    return {
        TelefoneMgr: _FoneMgr,
        ContatoMgr: _ContatoMgr,
        AgendamentoMgr: _AgendamentoMgr
    };

}

window.Templates = window.Templates || {};
window.Templates.Recall = window.Templates.Recall || {};
window.Templates.Recall.Chassi = __Chassi();

const FoneMgrTemplate = __Chassi().TelefoneMgr;
const ContatoMgrTemplate = __Chassi().ContatoMgr;
const AgendamentoMgrTemplate = __Chassi().AgendamentoMgr;

export { __Chassi as ChassiTemplate, FoneMgrTemplate, ContatoMgrTemplate, AgendamentoMgrTemplate };
