using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.PesquisaProprietario;
using Pnukee.ERP.Interfaces.BackEnd.Gerais;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;
using Serilog;

namespace Pnukee.ERP.ErpMec.Recall.PesquisaProprietario
{
    internal static class GatewaysCache
    {
        public static ChassiInfoGateway[] ChassiGateways { get; set; }
        public static ContatosInfoGateway[] ContatosGateways { get; set; }
    }


}

internal sealed class ProprietarioScanService
{
    private readonly ILoggerManager _LogManager;
    private readonly APIConfigsContainer[] _APIsConfigs;


    private ChassiInfoGateway[] ChassiGateways => GatewaysCache.ChassiGateways ??= BufferChassiGateways();
    private ContatosInfoGateway[] ContatosGateways => GatewaysCache.ContatosGateways ??= BufferContatosGateways();


    public ProprietarioScanService(ILoggerManager LogManager, APIConfigsContainer[] APIsConfigs)
    {
        _LogManager = LogManager;
        this.Log = _LogManager.IniciarContexto("ProprietarioScanner").CriarLogger();
        _APIsConfigs = APIsConfigs;
    }

    private ILogger Log { get; set; }

    public RetornoDeOperacao<PesquisaDeProprietario> BuscarProprietarioDoChassi(IIDentificadorDeVeiculo Veiculo)
    {
        var DadosDeConsumo = new List<SaldoDeServices>();

        DonoDeVeiculoScanInfo DonoResult = null;

        foreach (var ChassiGateway in ChassiGateways)
        {
            var Ret = ChassiGateway.ObterProprietarioPeloChassiOuPlaca(Veiculo);
            if (!Ret)
            {
                this.Log
                    .AddVar("IDent Veiculo", Veiculo)
                    .AddVar("Gateway", ChassiGateway.Nome)
                    .Error(Ret.Exception, "Ocorreu um erro no gateway de pesquisa de proprietário");
                continue;
            }

            if (Ret.Retorno.SaldoConsmido)
            {
                DadosDeConsumo.Add(new SaldoDeServices(ChassiGateway.Nome, Ret.Retorno.SaldoRestante, Ret.Retorno.CustoPesquisa, TiposDeConsultaDeProprietario.CHASSI));
            }

            if (Ret.Retorno.Encontrado)
            {
                DonoResult = Ret.Retorno;
                break;
            }
        }

        if (DonoResult is null)
        {
            Log.Warning("Não foi localizado nenhum registro de proprietário para o chassi: {Chassi}", Veiculo.Chassi);
            return new RetornoDeOperacao<PesquisaDeProprietario>(new PesquisaDeProprietario(DadosDeConsumo.ToArray()));
        }

        ProprietarioScanInfo PropResult = null;

        foreach (var ContatosGateway in ContatosGateways)
        {
            var Ret = ContatosGateway.ObterProprietarioPeloUDoc(DonoResult.Dono.UDoc);
            if (!Ret)
            {
                this.Log
                    .AddVar("Chassi", Veiculo.Chassi)
                    .AddVar("Dono Do Veiculo", DonoResult.Dono)
                    .AddVar("Gateway", ContatosGateway.Nome)
                    .Error(Ret.Exception, "Ocorreu um erro no gateway de pesquisa de contatos de proprietário");
                continue;
            }

            if (Ret.Retorno.SaldoConsmido)
            {
                DadosDeConsumo.Add(new SaldoDeServices(ContatosGateway.Nome, Ret.Retorno.SaldoRestante, Ret.Retorno.CustoPesquisa, TiposDeConsultaDeProprietario.PROPRIETARIO));
            }

            if (Ret.Retorno.Encontrado)
            {
                PropResult = Ret.Retorno;
                break;
            }
        }

        if (PropResult is null)
        {
            Log.ToWarning($"Não foi obtido nenhum registro de pesquisa para o UDoc: {DonoResult.Dono.UDoc:UDoc}");
            return new RetornoDeOperacao<PesquisaDeProprietario>(new PesquisaDeProprietario(DadosDeConsumo.ToArray()));
        }

        return new RetornoDeOperacao<PesquisaDeProprietario>(new PesquisaDeProprietario(
            PropResult.Proprietario,
            DadosDeConsumo.ToArray())
        {
            RetornosDeAPI = new[]
                 {
                     DonoResult.APIResult,
                     PropResult.APIResult,
                 }
        }
        );

    }

    private ChassiInfoGateway[] BufferChassiGateways()
    {

        var Types = typeof(GatewaysCache).Assembly.GetTypes().Where(x => x.IsAssignableTo(typeof(ChassiInfoGateway)) && !x.IsInterface && !x.IsAbstract);
        return Types.Select(x =>
        {
            var LM = _LogManager.IniciarContexto(_LogManager.CurrentContexto);
            return (ChassiInfoGateway)Activator.CreateInstance(x, LM, _APIsConfigs);
        }).ToArray();
    }

    private ContatosInfoGateway[] BufferContatosGateways()
    {
        var Types = typeof(GatewaysCache).Assembly.GetTypes().Where(x => x.IsAssignableTo(typeof(ContatosInfoGateway)) && !x.IsInterface && !x.IsAbstract);
        return Types.Select(x =>
        {
            var LM = _LogManager.IniciarContexto(_LogManager.CurrentContexto);
            return (ContatosInfoGateway)Activator.CreateInstance(x, LM, _APIsConfigs);
        }).ToArray();
    }

}

public class PesquisaDeProprietarioException : ERPException
{

}

