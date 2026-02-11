using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.ERP.Modulos.Identidades.DTOs;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.Modulos.Identidades.Data.SaverSets
{
    internal class OperadorSaverSet : SaverSet<Operador>
    {
        private readonly string _Username;
        private readonly string _HashSenha;
        private readonly ClassesDeAcesso _ClassesDeAcesso;

        public OperadorSaverSet(Operador Operador) : base(Operador)
        {
            if (Operador.RegistroID <= 0)
            {
                throw new InvalidOperationException("Este construtor não pode ser usado para cadastro de novos operadores.");
            }
        }

        public OperadorSaverSet(Operador Operador, string Username, string HashSenha, ClassesDeAcesso ClassesDeAcesso) : base(Operador)
        {
            _Username = Username;
            _HashSenha = HashSenha;
            _ClassesDeAcesso = ClassesDeAcesso;
        }

        #region Overrides of SaverSet<Operador>

        public override SaverPackInfo ObterSaverPackInfo()
        {

            var SP = CriarSaverPackInfo("operadores", "operadorid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("nome", o.Nome.PCase(), BDDataTypes.STRING, 50);

            if (SP.NovoRegistro)
            {
                SP.Campos.Adicionar("username", _Username.ToLowerInvariant(), BDDataTypes.STRING, 120);
                SP.Campos.Adicionar("senha", _HashSenha, BDDataTypes.STRING, 128);
                SP.Campos.Adicionar("reset_senha", true, BDDataTypes.BOOLEAN);
                SP.Campos.Adicionar("classe", _ClassesDeAcesso, BDDataTypes.SMALLINT);
            } else
            {

                if (!(_Username.IsNullOrEmpty() || _HashSenha.IsNullOrEmpty()))
                {
                    SP.Campos.Adicionar("username", _Username.ToLowerInvariant(), BDDataTypes.STRING, 120);
                    SP.Campos.Adicionar("senha", _HashSenha, BDDataTypes.STRING, 128);
                }

                if (_ClassesDeAcesso != ClassesDeAcesso.INDEFINIDO)
                {
                    SP.Campos.Adicionar("classe", _ClassesDeAcesso, BDDataTypes.SMALLINT);
                }
            }

            return SP;


        }

        #endregion
    }
}
