using Pnukee.Framework.Net;

namespace Pnukee.ERP.Interfaces.Gerais
{
    public interface IObjetoFactory<in T> where T : Enum
    {
        IReadOnlyObjetoNomeIndex ObterObjeto(T ObjetoTipo, int RegistroID);
        OT ObterObjeto<OT>(T ObjetoTipo, int RegistroID) where OT : IReadOnlyObjetoNomeIndex;
    }
}
