using Mapster;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Juridico.Models.Response
{
    public class Operador : IResponseModel, IOperador
    {
        public Operador(DefinicoesDeOperador OperadorDefs)
        {
            OperadorDefs.OperadorInfo.Adapt(this);
            OperadorDefs.Operador.Adapt(this);

            this.Nome = OperadorDefs.Operador.Nome.PCase();

            this.ClasseDeAcesso = new EnumInfo<ClassesDeAcesso>((int)OperadorDefs.Operador.ClasseDeAcesso);
            this.Email = OperadorDefs.Email.ToLowerInvariant();

            if (OperadorDefs.PerfilAssociado is not null)
            {
                this.PerfilAssociado = new ObjetoNomeIndex(OperadorDefs.PerfilAssociado.RegistroID, OperadorDefs.PerfilAssociado.Nome);
            }
        }

        public string[] Permissoes { get; set; }
        public string[] Proibicoes { get; set; }
        public ObjetoNomeIndex PerfilAssociado { get; set; }

        [AdaptIgnore]
        public EnumInfo<ClassesDeAcesso> ClasseDeAcesso { get; set; }

        #region Implementation of IReadOnlyObjetoIndexado

        public int RegistroID { get; set; }

        #endregion

        #region Implementation of IReadOnlyObjetoNomeIndex

        public string Nome { get; set; }

        #endregion

        public bool Bloqueado { get; set; }
        public DateTime DataCadastro { get; set; }
        public int OperadorID { get; set; }
        public DateTime UltimoLogon { get; set; }
        public string Email { get; set; }
    }


}
