/*jshint esversion: 6 */
//Extensões de Prototype
//========================================================================= STRINGS
//#region Extensões de Strings
if (!String.prototype.superTrim) {
    String.prototype.superTrim = function () {

        let niData;

        if (this.toString().lastIndexOf('  ') > -1) {
            niData = this.replace('  ', ' ');
            return niData.toString().superTrim();
        } else {
            return (this.toString().trim());
        }
    };
}

if (!String.prototype.startsWith) {
    String.prototype.startsWith = function (str) {
        return this.indexOf(str) === 0;
    };
}

if (!String.prototype.endsWith) {
    String.prototype.endsWith = function (searchString, position) {
        var subjectString = this.toString();
        if (position === undefined || position > subjectString.length) {
            position = subjectString.length;
        }
        position -= searchString.length;
        var lastIndex = subjectString.indexOf(searchString, position);
        return lastIndex !== -1 && lastIndex === position;
    };
}

if (!String.prototype.hashCode) {

    String.prototype.hashCode = function () {
        var hash = 0, i, chr;
        if (this.length === 0) return hash;
        for (i = 0; i < this.length; i++) {
            chr = this.charCodeAt(i);
            hash = ((hash << 5) - hash) + chr;
            hash |= 0; // Convert to 32bit integer
        }
        return hash;
    };
}
//#endregion
//========================================================================= ARRAYS
//#region Extensões de Array
if (!Array.prototype.AddOrdenado) {
    Array.prototype.AddOrdenando = function (el, compareFn = null) {

        if (!compareFn) {
            this.push(el);
            this.sort();
            return this;
        }

        this.splice((function (arr) {
            let m = 0;
            let n = arr.length - 1;

            while (m <= n) {
                const k = (n + m) >> 1;
                const cmp = compareFn(el, arr[k]);

                if (cmp > 0) m = k + 1;
                else if (cmp < 0) n = k - 1;
                else return k;
            }

            return -m - 1;
        })(this), 0, el);

        return this.length;
    };
}

if (!Array.prototype.GetItem) {
    Array.prototype.GetItem = function (testeFunction) {

        for (let i = 0; i < this.length; i++) {
            if (testeFunction(this[i], i)) {
                return this[i];
            }

        }

        return undefined;
    }
}

if (!Array.prototype.Where) {
    Array.prototype.Where = function (testeFunction) {

        const Ret = [];

        for (let i = 0; i < this.length; i++) {
            if (testeFunction(this[i], i)) {
                Ret.push(this[i]);
            }

        }

        return Ret;
    }
}

if (!Array.prototype.RemoveItem) {
    Array.prototype.RemoveItem = function (testeFunction) {

        for (let i = 0; i < this.length; i++) {
            if (testeFunction(this[i])) {
                this.Remove(i);
                break;
            }

        }
    }
}

if (!Array.prototype.Remove) {
    Array.prototype.Remove = function (index) {
        this.splice(index, 1);
    }
}
//#endregion
//========================================================================= Datas
if (!Date.prototype.dateAdd) {
    Date.prototype.dateAdd = function (Tipo, quant) {
        var date = new Date(this.valueOf());
        if (Tipo.endsWith("s")) {
            Tipo = Tipo.substr();
        }
        switch (Tipo.toLowerCase()) {
            case 'd':
            case 'day':
            case 'dia':
                date.setDate(date.getDate() + quant);
                break;
            case 'mm':
            case 'month':
            case 'mes':
                date.setDate(date.getMonth() + quant);
                break;
            case 'y':
            case 'year':
            case 'ano':
                date.setDate(date.getFullYear() + quant);
                break;
            case 'h':
            case 'hour':
            case 'hora':
                date.setDate(date.getHours() + quant);
                break;
            case 'm':
            case 'minute':
            case 'minuto':
                date.setDate(date.getMinutes() + quant);
                break;
            case 's':
            case 'second':
            case 'segundo':
                date.setDate(date.getSeconds() + quant);
                break;
            default:
                throw 'Tipo não suportado';
        }

        return date;
    }
}
if (!Date.prototype.format) {

    Date.prototype.format = function (formato) {


        if (!formato) {
            formato = 'D/M/Y H:m';
        }

        const value = {
            D: this.getDate().toString().padStart(2, '0'),
            d: this.getDate().toString().padStart(2, '0'),
            M: (+this.getMonth() + 1).toString().padStart(2, '0'),
            Y: this.getFullYear().toString().padStart(4, '0'),
            y: (parseInt(this.getYear()) - 100).toString().padStart(2, '0'),

            H: this.getHours().toString().padStart(2, '0'),
            m: this.getMinutes().toString().padStart(2, '0'),
            S: this.getSeconds().toString().padStart(2, '0'),
        }

        for (let i in value) {
            let r = new RegExp(i, 'g');
            let len = (formato.match(r) || []).length;
            if (len > 0) {
                r = new RegExp(i + '+', 'g');
                var replace = value[i];
                formato = formato.replace(r, replace);
            }
        }
        return formato;
    }
}
