using System;
using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Models;

public class ObservacaoDeConvocacao : ObjetoIndexado
{
    public DateTime Data { get; set; }
    public NomeIndex Operador { get; set; }
    public string Observacao { get; set; }
}