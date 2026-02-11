using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.Interfaces.BackEnd.Gerais;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.PesquisaProprietario;

internal abstract class ChassiInfoGateway : APIGatewayBase
{

    protected ChassiInfoGateway(LoggerManager LogManager, APIConfigsContainer[] Configs) : base(LogManager, Configs)
    {
    }

    public RetornoDeOperacao<DonoDeVeiculoScanInfo> ObterProprietarioPeloChassiOuPlaca(IIDentificadorDeVeiculo IDentVeiculo)
    {
        try
        {
            return PesquisarProprietarioPeloChassiOuPlaca(IDentVeiculo);
        } catch (Exception e)
        {
            Log
                .AddVar("IDent Veiculo", IDentVeiculo)
                .AddVar("Gateway", Nome)
                .Error(e, "Ocorreu um erro no gateway de pesquisa de proprietário");
            return new RetornoDeOperacao<DonoDeVeiculoScanInfo>(e);
        }
    }

    protected abstract RetornoDeOperacao<DonoDeVeiculoScanInfo> PesquisarProprietarioPeloChassiOuPlaca(IIDentificadorDeVeiculo IDentVeiculo);



}