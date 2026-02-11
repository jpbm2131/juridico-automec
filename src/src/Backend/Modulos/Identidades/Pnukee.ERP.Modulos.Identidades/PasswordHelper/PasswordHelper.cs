using Pnukee.ERP.Interfaces.BackEnd.Auth;

namespace Pnukee.ERP.Modulos.Identidades.PasswordHelper
{
    public static class PasswordHelper
    {

        public static string GerarHashDeCredenciais(ICredenciais Credenciais)
        {



            if (Credenciais == null) throw new ArgumentNullException(nameof(Credenciais));

            if (Credenciais.Username.IsNullOrEmpty())
            {
                throw new NullReferenceException("O username passado nas credenciais não pode conter um valor nulo ou de string vazia.");
            }

            if (Credenciais.Senha.IsNullOrEmpty(false))
            {
                throw new NullReferenceException("A senha passada nas credenciais não pode conter um valor nulo.");
            }

            //var Formater = new ArgonBuilder(Hash, Salt, Segredo, ARGON_ENGINE, MEM_FACTOR, INTERACOES, PARALELISMO);
            return ArgonBuilder.CalcularHash(Credenciais).FormatarHash();

        }

        public static ValidacaoResults ValidarHashDeCredenciais(string CurrentHash, ICredenciais Credenciais)
        {
            if (Credenciais == null) throw new ArgumentNullException(nameof(Credenciais));
            if (CurrentHash.IsNullOrEmpty() || Credenciais.Senha.IsNullOrEmpty() || Credenciais.Username.IsNullOrEmpty()) { return ValidacaoResults.INVALIDO; }

            //var v = GerarHashDeCredenciais(Credenciais);

            var Argon = new ArgonBuilder(CurrentHash);
            if (Argon.Invalido) { return ValidacaoResults.INVALIDO; }


            return Argon.ValidarCredenciais(Credenciais);
        }







    }
}
