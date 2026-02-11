const ListaProcsControl = function (JSCore, $, AutoInit = true) {

    let _DataTable;
    const _$Grid = $('#GridProcessos');
    const _Tempates = window.Templates.Juridico.Index;
    let _CurrentOrdenacaoReport = 'número';
    let _ReportFilter = {
        Processo: null,
        Parte: null,
        Comarca: null,
        Natureza: null,
        ValorCausa: null,
        Unidade: null,
        Probabilidade: null,
        Resultado: null
    }
    const Me = {
        Init: () => {

            Me.InitDataTable();
            Me.BindEvents();

        },
        BindEvents: () => {
            $('#GridProcessos th').on('click', Me.OrdenarParaReport);
            $('#linkReport').on('click', Me.OnGerarReport);
            $('table input, table select').on('change', Me.PrepararReport);

        },
        RebindDataTableEvents: () => {

            $('tbody>tr>td', _$Grid).not('td:first-child').on('click', Me.ExpandirRow);
        },
        InitDataTable: () => {

            _DataTable = new DataTable(_$Grid[0],
                {
                    sort: '*',
                    filters: [
                        true,
                        true,
                        true,
                        'select',
                        true,
                        true,
                        'select',
                        'select'
                    ],
                    pagingDivSelector: '#Paginador',
                    pagingListClass: 'pagination pagination-flat',
                    filterSelectClass: '',
                    filterText: 'Pesquise',
                    paging: true,
                    pageSize: 2000,
                    pagingType: 'full_numbers',
                    afterRefresh: Me.RebindDataTableEvents
                });

            setTimeout(() => {
                $('#Paginador ul li').addClass('page-item');
            }, 1000);
        },
        OnGerarReport: (e) => {

            e.preventDefault();

            let Query = 'processo=' + encodeURIComponent((!_ReportFilter.Processo || _ReportFilter.Processo.length === 0) ? '~' : _ReportFilter.Processo);
            Query += '&parte=' + encodeURIComponent((!_ReportFilter.Parte || _ReportFilter.Parte.length === 0) ? '~' : _ReportFilter.Parte);
            Query += '&Comarca=' + encodeURIComponent((!_ReportFilter.Comarca || _ReportFilter.Comarca.length === 0) ? '~' : _ReportFilter.Comarca);
            Query += '&Natureza=' + encodeURIComponent((!_ReportFilter.Natureza || _ReportFilter.Natureza.length === 0) ? '~' : _ReportFilter.Natureza);
            Query += '&ValorCausa=' + encodeURIComponent((!_ReportFilter.ValorCausa || _ReportFilter.ValorCausa.length === 0) ? '~' : _ReportFilter.ValorCausa);
            Query += '&Unidade=' + encodeURIComponent((!_ReportFilter.Unidade || _ReportFilter.Unidade.length === 0) ? '~' : _ReportFilter.Unidade);
            Query += '&Probabilidade=' + encodeURIComponent((!_ReportFilter.Probabilidade || _ReportFilter.Probabilidade.length === 0) ? '~' : _ReportFilter.Probabilidade);
            Query += '&Resultado=' + encodeURIComponent((!_ReportFilter.Resultado || _ReportFilter.Resultado.length === 0) ? '~' : _ReportFilter.Resultado);

            const EndPoint = JSCore.API.MapEndPoint(1, `/juridico/processos/relatorio?Ordenacao=${encodeURI(_CurrentOrdenacaoReport)}&${Query}`);

            JSCore.API.Get(EndPoint,
                JSCore.API.Token,
                () => {
                    $('i', e.currentTarget).removeClass('fa-light fa-print').addClass('fa-solid fa-cog fa-spin');
                    $('span', e.currentTarget).text("Gerando Relatório");

                    $(e.currentTarget).addClass('disabled');
                    return e.currentTarget;
                },
                (sucesso, dados, ExData) => {

                    $('i', ExData).removeClass('fa-solid fa-cog fa-spin').addClass('fa-light fa-print');
                    $('span', e.currentTarget).text("Gerar Relatório");

                    $(ExData).removeClass('disabled');

                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        return;
                    }

                    const blob = new Blob([dados.payload], { type: dados.type || 'application/octet-stream' });
                    var filename = "Relatório de Processos.pdf";

                    const blobURL = window.URL.createObjectURL(blob);
                    const tempLink = document.createElement('a');
                    tempLink.style.display = 'none';
                    tempLink.href = blobURL;
                    tempLink.setAttribute('download', filename);

                    if (typeof tempLink.download === 'undefined') {
                        tempLink.setAttribute('target', '_blank');
                    }

                    document.body.appendChild(tempLink);
                    tempLink.click();
                    document.body.removeChild(tempLink);

                    setTimeout(() => {
                        // Para Firefox é necessario um delay para revogar o objeto de Url
                        window.URL.revokeObjectURL(blobURL);
                    }, 100);

                    JSCore.Popup.Toast.Sucesso("O relatório foi gerado.\nVerifique nos downloads", "Relatório Gerado");
                });


        },
        OrdenarParaReport: (e) => {
            _CurrentOrdenacaoReport = e.currentTarget.dataset.ord;
        },
        ExtrairDados: function () {

            const $Rows = $('tbody>tr', _$Grid);

            const Ret = [];
            $Rows.each((i, o) => {


                Ret.push(
                    Array.from(o.children).reduce(function (Interator, o, i, col) {

                        Interator.push(o.innerText);
                        return Interator;

                    }, [])
                );

            });

            console.log(Ret);
            return Ret;

        },
        ExpandirRow: (e) => {

            if ($(e.currentTarget).parent().hasClass('js-tr-expandida')) return;

            $('.js-grid-details-row').closest('tr').remove();
            $('.js-tr-expandida').removeClass('js-tr-expandida tr-expandida');

            const $TR = $(_Tempates.ObterRowDetalhesWrap(_DataTable.options.nbColumns, 0));
            $(e.currentTarget).parent().addClass('js-tr-expandida tr-expandida').after($TR);

            const ProcID = $('input[data-ref="ProcessoID"]', e.currentTarget.parentElement).val();

            setTimeout(() => {

                const $Container = $('.js-grid-details-row-content', $TR);
                //$Container.addClass('animate__animated animate__zoomIn animate__faster');
                Me.CarregarDetalhesDoProcesso(ProcID, $Container);
            }, 100);

        },
        CarregarDetalhesDoProcesso: (ProcessoID, $Container) => {

            const Lock = JSCore.Lock('.js-grid-details-row-content');

            const EndPoint = JSCore.API.MapEndPoint(1, `/juridico/processo/${ProcessoID}`);

            JSCore.API.Get(EndPoint,
                JSCore.API.Token,
                () => {
                    return {
                        Lock: Lock,
                        Container: $Container
                    }
                },
                (sucesso, dados, ExData) => {


                    if (!sucesso) {
                        JSCore.Popup.Toast.Erro(JSCore.API.TryGetError(dados), 'Erro Ocorrido');
                        ExData.Container.closest('tr').remove();
                        return;
                    }

                    ExData.Lock.UnLock();

                    if (dados.payload) {
                        dados = dados.payload;
                    }

                    Me.ExibirProcessoDetalhes(dados.data, ExData.Container);
                });


        },
        ExibirProcessoDetalhes: (Processo, $Container) => {
            $Container.append(_Tempates.ObterDetalhesDoProcesso(Processo));
        },
        PrepararReport: () => {

            _ReportFilter = {
                Processo: $('input[data-filter="0"]').val(),
                Parte: $('input[data-filter="1"]').val(),
                Comarca: $('input[data-filter="2"]').val(),
                Natureza: $('select[data-filter="3"]').val(),
                ValorCausa: $('input[data-filter="4"]').val(),
                Unidade: $('input[data-filter="5"]').val(),
                Probabilidade: $('Select[data-filter="6"]').val(),
                Resultado: $('Select[data-filter="7"]').val(),
            }

            console.log(_ReportFilter);

        }

    };

    // Retorno de Objeto

    const _ListaProcs = {
        Init: Me.Init
    };

    Object.defineProperties(_ListaProcs,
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

    return _ListaProcs;
}
JSCore.Pronto((JSCore, $) => {

    window.ListaProcs = new ListaProcsControl(JSCore, $);
    window.Sentry.configureScope(scope => scope.setTransactionName('Juridico-Listagem-Procs'));

});