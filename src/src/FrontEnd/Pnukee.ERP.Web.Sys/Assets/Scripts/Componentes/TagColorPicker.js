
(function ($) {

    $.fn.TagColorPicker = function (Options) {

        $.fn.TagColorPicker.Defaults = {
            startBGColor: '#cccccc',
            iconClass: 'fa-solid fa-arrows-rotate',
            paleta: [
                ['#000', '#444', '#666', '#999', '#ccc', '#eee', '#f3f3f3', '#fff'],
                ['#f00', '#f90', '#ff0', '#0f0', '#0ff', '#00f', '#90f', '#f0f'],
                ['#f4cccc', '#fce5cd', '#fff2cc', '#d9ead3', '#d0e0e3', '#cfe2f3', '#d9d2e9', '#ead1dc'],
                ['#ea9999', '#f9cb9c', '#ffe599', '#b6d7a8', '#a2c4c9', '#9fc5e8', '#b4a7d6', '#d5a6bd'],
                ['#e06666', '#f6b26b', '#ffd966', '#93c47d', '#76a5af', '#6fa8dc', '#8e7cc3', '#c27ba0'],
                ['#c00', '#e69138', '#f1c232', '#6aa84f', '#45818e', '#3d85c6', '#674ea7', '#a64d79'],
                ['#900', '#b45f06', '#bf9000', '#38761d', '#134f5c', '#0b5394', '#351c75', '#741b47'],
                ['#600', '#783f04', '#7f6000', '#274e13', '#0c343d', '#073763', '#20124d', '#4c1130']
            ],
            exibirPaleta: false,
            exibirSomentePaleta: false,
            onDrag: null,
            onChange: null
        }

        const Opts = $.extend($.fn.TagColorPicker.Defaults, Options);

        const $Elements = this;

        const HasSpectrum = !!($.fn.spectrum);

        function HexConverter(rgb) {
            const hexDigits = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'a', 'b', 'c', 'd', 'e', 'f'];

            function rgb2hex(RGB) {
                RGB = RGB.match(/^rgb\((\d+),\s*(\d+),\s*(\d+)\)$/);
                return '#' + hex(RGB[1]) + hex(RGB[2]) + hex(RGB[3]);
            }

            function hex(x) {
                return isNaN(x) ? '00' : hexDigits[(x - x % 16) / 16] + hexDigits[x % 16];
            }

            return rgb2hex(rgb);
        }

        const Me = {
            Init: () => {

                Me.SetUI();
            },
            SetUI: () => {
                $Elements.each((i, o) => {

                    if (o.TagColorPickerInited) return;

                    const $o = $(o);
                    const r = /^#[0-9A-f]{6}$/i;
                    const DataTagBGcolor = o.dataset.tagBgColor;

                    if (DataTagBGcolor && r.test(DataTagBGcolor)) {
                        Opts.startBGColor = DataTagBGcolor;
                    }

                    $o.addClass('c-tag-color-picker');

                    $o.append(`<input type="color" value="${Opts.startBGColor}"/><i class="${Opts.iconClass}"></i>`);

                    const $Input = $('input', $(o));

                    if (HasSpectrum) {
                        $Input.addClass('spectrum-input');

                        const SpectrumOpts = {
                            showInput: false,
                            move: (color) => { Me.SetColor($Input, color.toHexString()); },
                            change: (color) => { Me.OnInputColorChange($Input, color.toHexString()); }
                        }

                        if (Opts.exibirPaleta || Opts.exibirSomentePaleta) {
                            SpectrumOpts.showPalette = true;
                            SpectrumOpts.palette = Opts.paleta;
                        }

                        if (Opts.exibirSomentePaleta) {
                            SpectrumOpts.showPaletteOnly = true;
                        }

                        $o.spectrum(SpectrumOpts);


                    } else {

                        $Input[0].oninput = (e) => {
                            Me.SetColor($(e.target), e.target.value);
                        }
                        $Input[0].change = (e) => {
                            Me.OnInputColorChange($(e.target), e.target.value);
                        }
                    }

                    Me.DisplayCor($Input, Opts.startBGColor);
                    o.TagColorPickerInited = true;

                });
            },
            InvertColor: (Cor, bw) => {

                if (Cor.indexOf('#') === 0) {
                    Cor = Cor.slice(1);
                }

                if (Cor.length === 3) {
                    Cor = Cor[0] + Cor[0] + Cor[1] + Cor[1] + Cor[2] + Cor[2];
                }

                Cor = Me.padZero(Cor, 6);

                if (Cor.length !== 6) {
                    throw new Error('Cor inválida: #' + Cor + '.');
                }
                var r = parseInt(Cor.slice(0, 2), 16),
                    g = parseInt(Cor.slice(2, 4), 16),
                    b = parseInt(Cor.slice(4, 6), 16);
                if (bw) {
                    return (r * 0.299 + g * 0.587 + b * 0.114) > 186
                        ? '#000000'
                        : '#FFFFFF';
                }
                // invert color components
                r = (255 - r).toString(16);
                g = (255 - g).toString(16);
                b = (255 - b).toString(16);
                // pad each with zeros and return
                return `#${Me.padZero(r)}${Me.padZero(g)}${Me.padZero(b)}`;


            },
            padZero: (str, len) => {
                len = len || 2;
                const zeros = new Array(len).join('0');
                return (zeros + str).slice(-len);
            },
            OnInputColorChange: ($Input, Cor) => {


                const I = $('i', $Input.parent())[0];
                const div = $Input.closest('.c-tag-color-picker')[0];

                const ForeCor = Me.InvertColor(Cor, true);
                $(I).css('color', ForeCor);

                div.dataset.tagBgColor = Cor.toLowerCase();
                div.dataset.tagFgColor = ForeCor.toLowerCase();

                if (Opts.onChange && typeof Opts.onChange === 'function') {

                    //const ForeCor = window.getComputedStyle(I, null)['color'];

                    Opts.onChange(div, Cor.toLowerCase(), ForeCor.toLowerCase());
                }
            },
            DisplayCor: ($Input, Cor) => {


                const div = $Input.closest('.c-tag-color-picker')[0];
                const I = $('i', $Input.parent())[0];

                div.style.background = Cor;
                I.style.color = Me.InvertColor(Cor, true);
            },
            SetColor: ($Input, Cor) => {

                Me.DisplayCor($Input, Cor);

                const I = $('i', $Input.parent())[0];
                const div = $Input.closest('.c-tag-color-picker')[0];

                const ForeCor = HexConverter(window.getComputedStyle(I, null)['color']);

                div.dataset.tagBgColor = Cor;
                div.dataset.tagFgColor = ForeCor;

                if (Opts.onDrag && typeof Opts.onDrag === 'function') {

                    const ForeCor = window.getComputedStyle(I, null)['color'];

                    Opts.onDrag(div, Cor, ForeCor);
                }
            },
            RandomizeColor: () => {

                $Elements.each((i, o) => {
                    const randomColor = Math.floor(Math.random() * 16777215).toString(16);
                    Me.SetColor($('input', o), `#${randomColor}`);
                });
            },
            Enable: () => {
                $Elements.each((i, o) => {
                    if (HasSpectrum) {
                        $(o).spectrum('enable');
                    }
                    $(o).prop('disabled', false);
                });
            },
            Disable: () => {
                $Elements.each((i, o) => {
                    if (HasSpectrum) {
                        $(o).spectrum('disable');
                    }
                    $(o).prop('disabled', true);
                });
            }
        };


        const _TagColorPicker = {
            Init: Me.Init,
            RandomizeColor: Me.RandomizeColor,
            Enable: Me.Enable,
            Disable: Me.Disable
        };

        Me.Init();

        return _TagColorPicker;
    }

}(jQuery));