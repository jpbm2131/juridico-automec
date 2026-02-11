namespace Pnukee.ERP.Interfaces.Gerais
{
    public abstract class Objeto
    {
        protected abstract string GetToString();

        public override string ToString()
        {
            return this.GetToString() ?? this.GetType().FullName;
        }
    }
}
