using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Locais;
using Pnukee.Framework.Net.Utils;

namespace Pnukee.ERP.Interfaces.Atributos
{
    public class Requerido : RequiredAttribute
    {
        public Requerido()
        {
            ErrorMessage = "Parâmetro requerido: {0}";
        }
    }

    public class RequeridoNonZero : RequiredAttribute
    {
        public RequeridoNonZero()
        {
            ErrorMessage = "Parâmetro requerido: {0}";
        }

        public override bool IsValid(object value)
        {
            var Ret = base.IsValid(value);
            if (!Ret) return false;

            if (Convert.ToInt64(value) <= 0)
            {
                this.ErrorMessage = "O parâmetro {0} deve ser um número inteiro maior que zero.";
                return false;
            }

            return true;
        }
    }

    public class Hora : ValidationAttribute
    {
        public bool Requerido { get; }

        public Hora(bool Requerido = false)
        {
            this.Requerido = Requerido;

        }

        public override bool IsValid(object value)
        {
            if (Requerido)
            {
                ErrorMessage = "Parâmetro requerido: {0}";

                if (value is null)
                {
                    return false;
                }

                if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
                {
                    if (value.ToString().IsNullOrEmpty())
                    {
                        return false;
                    }
                }

            }



            if (value is null)
            {
                return false;
            }

            if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
            {
                if (value.ToString().IsNullOrEmpty())
                {
                    return true;
                }
            } else
            {
                this.ErrorMessage = "O parâmetro {0} deve representar um horário no formato HH:mm (Ex. 23:59).";
                return false;
            }

            var R = new Regex(@"^(([0-1]{0,1}[0-9])|(2[0-3])):[0-5]{0,1}[0-9]$");
            if (!R.IsMatch(value.ToString()))
            {
                this.ErrorMessage = "O parâmetro {0} deve representar um horário no formato HH:mm (Ex. 23:59).";
                return false;
            }

            return true;

        }
    }

    public class UF : ValidationAttribute
    {
        public bool Requerido { get; }

        public UF(bool Requerido = true)
        {
            this.Requerido = Requerido;

        }

        public override bool IsValid(object value)
        {
            if (Requerido)
            {
                ErrorMessage = "Parâmetro requerido: {0}";

                if (value is null)
                {
                    return false;
                }

                if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
                {
                    if (value.ToString().IsNullOrEmpty())
                    {
                        return false;
                    }
                }

            }



            if (value is null)
            {
                return true;
            }

            if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
            {
                if (value.ToString().IsNullOrEmpty())
                {
                    return true;
                }
            } else
            {
                this.ErrorMessage = "O parâmetro {0} deve representar uma UF como nome ou sigla do estado.";
                return false;
            }



            try
            {
                var UFTeste = UFs.ObterUF(value.ToString());
                return true;
            } catch (Exception)
            {
                this.ErrorMessage = "O parâmetro {0} deve representar uma UF como nome ou sigla do estado.";
                return false;
            }



        }
    }
}
