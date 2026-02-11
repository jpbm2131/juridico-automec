using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Core.Responses.Models;

public class NomeIndex : ObjetoNomeIndex, IResponseModel
{
    public NomeIndex()
    {

    }

    public NomeIndex(IReadOnlyObjetoNomeIndex Objeto) : this(Objeto.RegistroID, Objeto.Nome)
    {

    }

    public NomeIndex(IReadOnlyObjetoIndexado Objeto, string Nome) : this(Objeto.RegistroID, Nome)
    {

    }

    public NomeIndex(int Index, string Nome)
    {
        this.Nome = Nome;
        this.RegistroID = Index;
    }

}