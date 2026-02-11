using System.ComponentModel;
using Pnukee.Framework.Net.Utils;

namespace Pnukee.ERP.Core.Responses
{
    public class EnumInfo<T> where T : Enum
    {
        private readonly T _Item;

        public EnumInfo(int Valor)
        {

            if (!Enum.IsDefined(typeof(T), Valor))
            {
                throw new InvalidOperationException("O enum não possui o valor " + Valor);
            }


            this._Item = (T)Enum.ToObject(typeof(T), Valor);

            this.Tipo = this.ToNome(this._Item);

            this.Valor = Valor;


        }

        public EnumInfo(string Tipo)
        {

            if (!Enum.IsDefined(typeof(T), Tipo))
            {
                throw new InvalidOperationException("O enum não possui a enumeração " + Tipo);
            }

            this._Item = (T)Enum.Parse(typeof(T), Tipo);
            this.Tipo = this.ToNome(this._Item);
            this.Valor = this.Valor;

        }

        public T GetEnumItem()
        {
            return _Item;
        }

        public int Valor { get; }

        public string Tipo { get; }
        public override string ToString()
        {
            return this.Valor.ToString() + " - " + this.Tipo;
        }
        private string ToNome(object Valor)
        {
            DescriptionAttribute attribute = this.GeEnumtAttribute<DescriptionAttribute>(Valor);
            return (attribute == null) ? StringEx.PCase(Valor.ToString().Replace("_", " ")) : attribute.Description;
        }

        private AT GeEnumtAttribute<AT>(object Value) where AT : Attribute
        {
            object[] customAttributes = Value.GetType().GetMember(Value.ToString())[0].GetCustomAttributes(typeof(AT), false);
            return (customAttributes.Length != 0) ? (AT)Convert.ChangeType(customAttributes[0], typeof(AT)) : null;

        }
    }
}
