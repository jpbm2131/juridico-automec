using Pnukee.Framework.Net;

namespace Pnukee.ERP.Interfaces.Gerais
{
    public class ObjetoNomeIndex : IObjetoNomeIndex
    {
        public string Nome { get; set; }
        public int RegistroID { get; set; }

        public ObjetoNomeIndex()
        {

        }

        public ObjetoNomeIndex(int RegistroID, string Nome)
        {
            this.RegistroID = RegistroID;
            this.Nome = Nome;
        }
        protected void Assign(IObjetoNomeIndex Base)
        {
            this.Nome = Base.Nome;
            this.RegistroID = Base.RegistroID;
        }

        public override string ToString()
        {

            var Nm = this.Nome ?? $"{{{this.GetType().Name}}} ";
            return Nm + $" - [{this.RegistroID}]";
        }


    }




}
