using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Pnukee.ERP.Interfaces.Exceptions;

namespace Pnukee.ERP.API.Inicializacao
{
    public static class ValidacaoErrorsFormater
    {
        public static ValidacaoErrorsException Format(ActionContext ActionContext)
        {
            var Errors = ActionContext.ModelState.ToList();

            var Erros = new List<string>();

            foreach (var Erro in Errors)
            {
                if (Erro.Value == null) continue;
                if (Erro.Value.ValidationState != ModelValidationState.Invalid) continue;

                foreach (var ErroItem in Erro.Value.Errors)
                {
                    Erros.Add(Localize(ErroItem, Erro.Key));
                }
            }

            return new ValidacaoErrorsException(Erros.ToArray());


        }

        private static string Localize(ModelError ErrorItem, string Param)
        {

            var Ret = ErrorItem.ErrorMessage;

            Ret = Ret.LocalizeRequerido(Param);
            Ret = Ret.LocalizeMinLen(Param);
            Ret = Ret.LocalizeRegex(Param);
            Ret = Ret.LocalizeString(Param);
            Ret = Ret.LocalizeRange(Param);
            Ret = Ret.LocalizeMaxLen(Param);
            Ret = Ret.LocalizeData(Param);

            return Ret;
        }

        private static string LocalizeRequerido(this string Ret, string Param)
        {

            var EmIngles = $"The {Param} field is required.";
            if (Ret.Equals(EmIngles, StringComparison.OrdinalIgnoreCase))
            {
                Ret = "O parâmetro " + Param + " é requerido.";
            }

            return Ret;
        }

        private static string LocalizeMinLen(this string Ret, string Param)
        {

            var EmIngles = $"The field {Param} must be a string or array type with a minimum length of";
            if (Ret.StartsWith(EmIngles, StringComparison.OrdinalIgnoreCase))
            {
                Ret = Ret.Remove(0, EmIngles.Length);
                Ret = $"O parâmetro {Param} deve ser uma string ou um array com um tamanho mínimo de" + Ret;
            }

            return Ret;


        }
        private static string LocalizeRegex(this string Ret, string Param)
        {

            var EmIngles = $"The field {Param} must match the regular expression";
            if (Ret.StartsWith(EmIngles, StringComparison.OrdinalIgnoreCase))
            {
                Ret = Ret.Remove(0, EmIngles.Length);
                Ret = $"O parâmetro {Param} deve casar com a expressão regular" + Ret;
            }

            return Ret;

        }

        private static string LocalizeString(this string Ret, string Param)
        {

            var EmIngles = $"The field {Param} must be a string with a minimum length of";
            if (Ret.StartsWith(EmIngles, StringComparison.OrdinalIgnoreCase))
            {
                var PtBr = $"O parâmetro {Param} deve ser uma string com um tamanho mínimo de";
                Ret = Ret.Remove(0, EmIngles.Length);
                Ret = PtBr + Ret;

                if (Ret.Contains("and a maximum length of"))
                {
                    Ret = Ret.Remove(Ret.Length - 1);
                    Ret = Ret.Replace("and a maximum length of", "e um tamanho máximo de");
                    Ret += " caracteres.";
                }

            }

            return Ret;

        }

        private static string LocalizeRange(this string Ret, string Param)
        {

            var EmIngles = $"The field {Param} must be between";
            if (Ret.StartsWith(EmIngles, StringComparison.OrdinalIgnoreCase))
            {
                var PtBr = $"O parâmetro {Param} deve ser um valor entre";
                Ret = Ret.Remove(0, EmIngles.Length);
                Ret = PtBr + Ret;

                Ret = Ret.Replace("and", "e");
            }

            return Ret;
        }
        private static string LocalizeMaxLen(this string Ret, string Param)
        {

            var EmIngles = $"The field {Param} must be a string or array type with a maximum length of";
            if (Ret.StartsWith(EmIngles, StringComparison.OrdinalIgnoreCase))
            {
                Ret = Ret.Remove(0, EmIngles.Length);
                Ret = $"O parâmetro {Param} deve ser uma string ou um array com um tamanho máximo de" + Ret;
            }

            return Ret;

            //
        }
        private static string LocalizeData(this string Ret, string Param)
        {

            var EmIngles1 = "The value '";
            var EmIngles2 = "' is not valid for Data.";
            if (Ret.StartsWith(EmIngles1, StringComparison.OrdinalIgnoreCase) && Ret.EndsWith(EmIngles2, StringComparison.OrdinalIgnoreCase))
            {
                Ret = @$"O parâmetro {Param} deve ser uma data válida no formato dd\MM\yyyy [HH:mm[:ss]] ou no formato ISO-8601 (preferencial).";
            }

            return Ret;


        }
    }
}
