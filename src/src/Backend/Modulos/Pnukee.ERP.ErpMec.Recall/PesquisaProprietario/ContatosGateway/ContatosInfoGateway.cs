using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.BackEnd.Gerais;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Docs;

namespace Pnukee.ERP.ErpMec.Recall.PesquisaProprietario;

internal abstract class ContatosInfoGateway : APIGatewayBase
{

    protected ContatosInfoGateway(LoggerManager LogManager, APIConfigsContainer[] Configs) : base(LogManager, Configs)
    {
    }

    public RetornoDeOperacao<ProprietarioScanInfo> ObterProprietarioPeloUDoc(UDoc UDoc)
    {
        try
        {
            return PesquisarProprietarioPeloUDoc(UDoc);
        } catch (Exception e)
        {
            Log
                .AddVar("UDoc", UDoc)
                .AddVar("Gateway", Nome)
                .Error(e, "Ocorreu um erro no gateway de pesquisa de proprietário");
            return new RetornoDeOperacao<ProprietarioScanInfo>(e);
        }
    }

    protected abstract RetornoDeOperacao<ProprietarioScanInfo> PesquisarProprietarioPeloUDoc(UDoc Chassi);


}