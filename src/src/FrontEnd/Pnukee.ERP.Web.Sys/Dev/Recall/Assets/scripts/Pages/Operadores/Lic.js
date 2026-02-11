const LicControl = function (JSCore, $, AutoInit = true) {

    //xTask: Incrementar Valores
    //xTask: Decrementar Valores

    //###Eventos
    // licmax =>        Disparado quando o limite de licenças é atingido
    // licdisponivel => Disparado quando há licença disponível

    if (!PageInfo || !PageInfo.licenciamento) {
        console.error('Deve existir um objeto PageInfo embendado no window com a propriedade licenciamento para o funcionamento do controle.');
    }

    const _$Container = $('.js-c-lic');

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {

        },
        Incrementar: () => {

            const Lic = PageInfo.licenciamento;

            Lic.emUso++;
            Lic.disponiveis--;
            if (Lic.disponiveis < 0) {
                Lic.disponiveis = 0;
            }

            Me.AtualizarUI();

            if (Lic.disponiveis <= 0) {
                $(_Lic).trigger('licmax')
            }
        },
        Decrementar: () => {

            const Lic = PageInfo.licenciamento;

            Lic.emUso--;
            Lic.disponiveis++;
            if (Lic.disponiveis < 0) {
                Lic.disponiveis = 0;
            }

            Me.AtualizarUI();

            if (Lic.disponiveis > 0) {
                $(_Lic).trigger('licdisponivel')
            }
        },
        AtualizarUI: () => {

            const Lic = PageInfo.licenciamento;
            const Perc = Math.round((Lic.emUso / Lic.totais) * 100, 0);
            const PB = $('.js-pbar').attr('title', Perc + '%').children('div').attr({
                'aria-valuenow': Perc + '%'
            }).css('width', Perc + '%').removeClass('bg-warning,bg-danger').addClass(Me.ObterPBCor(Perc));

            PB.parent().prev().text('Em uso: ' + Lic.emUso);

        },
        ObterPBCor(Percent) {
            if (Percent < 50) return "";
            if (Percent < 75) return "bg-warning";

            return "bg-danger";
        }
    };

    // Retorno de Objeto
    const _Lic = {
        Init: Me.Init,
        Incrementar: Me.Incrementar,
        Decrementar: Me.Decrementar
    };

    /*
    Object.defineProperties(_Lic,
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
    */

    if (AutoInit) {
        Me.Init();
    }

    return _Lic;
}

export default LicControl;