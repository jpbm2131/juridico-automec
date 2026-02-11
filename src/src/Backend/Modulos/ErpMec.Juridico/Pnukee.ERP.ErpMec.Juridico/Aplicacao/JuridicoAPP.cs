using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.ERP.Core.BackEnd.Kernel;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Core.Utils;
using Pnukee.ERP.ErpMec.Juridico.Code;
using Pnukee.ERP.ErpMec.Juridico.Data;
using Pnukee.ERP.ErpMec.Juridico.DTOs;
using Pnukee.ERP.ErpMec.Juridico.Modulo;
using Pnukee.ERP.Interfaces.BackEnd.Apps;
using Pnukee.ERP.Interfaces.BackEnd.Arquivos;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.ERP.Interfaces.Modulos;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.ERP.Notificacoes;
using Pnukee.ERP.Notificacoes.Notificadores;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;
using Pnukee.Framework.Net.Web;

#pragma warning disable CS1591

namespace Pnukee.ERP.ErpMec.Juridico.Aplicacao;

public class JuridicoAPP : JuridicoAPPBase, IObjetoFactory<TiposObjetosJuridicos>
{
    private readonly CacheControl _CacheControl = new CacheControl();
    private const string PASTA_STORAGE = "Juridico";

    private const string PERMISSAO_DE_MODULO = "juridico-operador";

    public JuridicoAPP(ISistema Sistema, JuridicoService Service) : base(Sistema, Service)
    {

    }


    public EspacoEmDisco ObterEspacoUtilizado(int ClienteID)
    {
        return Service.ObterEspacoUtilizado(ClienteID);
    }


    public RetornoDeOperacao<RegistroDeArquivo> SalvarArquivo(int ClienteID, IFormFile Arquivo, int OperadorID, bool ArquivoTemporario)
    {
        using var Tmr = new TimeAnalizer("Upload de Arquivo");

        using var FileStream = new MemoryStream();
        Arquivo.CopyTo(FileStream);
        FileStream.Position = 0;

        Log.ToVerbose($"Iniciando o upload de arquivo", new[]
        {
            new LogProp("Arquivo", Arquivo.FileName),
            new LogProp("Tamanho", FileStream.Length),
            new LogProp("Temporario",ArquivoTemporario)
        });

        using var Cn = IniciarLoteConexao(Service);

        var Configs = Service.ObterConfigsDoCliente(ClienteID);

        var EspacoEmDisco = Service.ObterEspacoUtilizado(ClienteID);
        if (EspacoEmDisco.EspacoDisponivel < FileStream.Length)
        {
            var Ex = new ERPException("O tamanho do arquivo excede o tamanho disponível da contratação", ErrorCodes.LIMITE_STORAGE_ATINGIDO);
            Log.ToError(Ex);
            return new RetornoDeOperacao<RegistroDeArquivo>(Ex);
        }


        var RegistroDeArquivo = new RegistroDeArquivo()
        {
            ClienteID = ClienteID,
            Nome = Arquivo.FileName,
            OperadorID = OperadorID,
            Tamanho = FileStream.Length,
            data = DateTime.Now
        };

        if (ArquivoTemporario)
        {
            RegistroDeArquivo.Expiracao = DateTime.Now.AddMinutes(Configs.ExpiracaoDeArquivoMinutos);
        }

        var RetRegistro = Service.RegistrarArquivo(RegistroDeArquivo);
        if (!RetRegistro)
        {
            Log.ToError(RetRegistro.Exception, $"Erro registrando o arquivo no banco.");
            return RetRegistro.ToRetornoDeOperacaoException<RegistroDeArquivo>();
        }

        Log.ToDebug($"Arquivo registrado no banco com {RegistroDeArquivo.RegistroID:RegistroID}");

        var StorageFile = new Arquivo()
        {
            CloudFilename = PASTA_STORAGE + "/" + RegistroDeArquivo.RegistroID + "_" + BitConverter.ToString(Crypto.MD5HashBytes(RegistroDeArquivo.Nome)).ToUpper().Replace("-", ""),
            OriginalFileName = RegistroDeArquivo.Nome,
            Dados = FileStream.ToArray(),
            ClienteID = ClienteID,
            RegistroID = RegistroDeArquivo.RegistroID
        };

        RegistroDeArquivo.CloudFilename = StorageFile.CloudFilename;
        StorageFile.MetaData = JsonConvert.SerializeObject(RegistroDeArquivo);

        Log.Debug($"Nome de arquivo no storage: {StorageFile.CloudFilename}"); ;

        var Ret = Sistema.Storage.SalvarArquivo(StorageFile);
        if (!Ret.IsOk)
        {
            Log.ToError(RetRegistro.Exception, $"Erro salvando o arquivo no storage.");
            RegistroDeArquivo.Status = ArquivoStoredStatus.ERRO;
            Service.RegistrarArquivo(RegistroDeArquivo);
            return Ret.ToRetornoDeOperacaoException<RegistroDeArquivo>();
        }


        RegistroDeArquivo.CloudName = StorageFile.CloudFilename;
        RegistroDeArquivo.Status = ArquivoStoredStatus.ARMAZENADO_CONFIRMADO;
        Service.RegistrarArquivo(RegistroDeArquivo);

        Log.ToVerbose($"Upload executado corretamente em {Tmr.Elapsed.TotalMilliseconds}.");

        return new RetornoDeOperacao<RegistroDeArquivo>(RegistroDeArquivo);

    }

    public RetOk ExcluirArquivo(int ClienteID, int ArquivoID, IOperador Operador)
    {

        using var CN = IniciarLoteConexao(Service);

        var Arquivo = Service.ObterArquivoInfoPeloID(ArquivoID);
        if (Arquivo is null)
        {
            return new RetOk(new ERPNotFoundException("Arquivo não encontrado"));
        }
        var RetProp = ConfirmarPropriedade(Arquivo, ClienteID, "Arquivo");
        if (!RetProp)
        {
            return RetProp;
        }

        var RetDel = Service.ExcluirRegistroDeArquivo(ArquivoID);
        if (!RetDel)
        {
            Log.ToError(RetDel.Exception);
            return RetDel;
        }

        Service.ExcluirArquivosNosStoragesAsync(Arquivo);

        return new RetOk();

    }

    public RetornoDeOperacao<Processo> CriarNovoProcesso(ISessao Sessao, Processo Processo, string[] ArquivosCodes)
    {

        using var CN = IniciarLoteConexao(Service);

        if (Processo.RegistroID == 0)
        {
            var Ret = Service.CriarProcesso(Processo, ArquivosCodes);
            if (!Ret)
            {
                Log.ToError(Ret.Exception, $"Erro Criando o processo");
                return Ret;
            }

            Ret.Retorno.Arquivos = Service.ObterArquivosDoProcesso(Ret.Retorno.RegistroID);

            Sistema.Notificador
                .AdicionarNotificacao(new NTFLink(
                    new NTFDestinos().AddClienteGrupo("Juridico", Sessao.Cliente.RegistroID),
                    "Novo Processo",
                    $"O processo {Processo.Numero} foi cadastrado.",
                    $"/juridico/processo/{Processo.RegistroID}")
                {
                    OperadorOrigemID = Sessao.Operador.RegistroID
                })
                .EnviarNotificacoes();

        } else
        {
            throw new InvalidOperationException("Este método só pode ser chamado para novos processos");
        }

        CN.Dispose();

        return new RetornoDeOperacao<Processo>(Processo);


    }

    public IOperadoresSource ObterOperadoresSource()
    {
        return Service;
    }

    public ConexaoLote IniciarConexaoDeLote()
    {
        return IniciarLoteConexao(Service);
    }

    public bool ChecarProcessoExistePeloNumero(string ProcessoNumero, int ClienteID, int IgnorarParaID = 0)
    {
        return Service.ChecarProcessoExistePeloNumero(ProcessoNumero, ClienteID, IgnorarParaID);
    }

    public Processo ObterProcesso(int ProcessoID)
    {

        using var BDCn = IniciarConexaoDeLote();

        var Proc = Service.ObterProcesso(ProcessoID);
        if (Proc is null)
        {
            return null;
        }

        Proc.ResultadoProcessual = Service.ObterResultadoProcessual(Proc.RefIDs.ResultadoProcessualID);
        Proc.Natureza = Service.ObterNaturezaJuridica(Proc.RefIDs.NaturezaID);
        Proc.Unidade = Service.ObterUnidade(Proc.RefIDs.UnidadeID);
        Proc.Unidade2 = Service.ObterUnidade(Proc.RefIDs.Unidade2ID);
        Proc.Probabilidade = Service.ObterProbabilidade(Proc.RefIDs.ProbabilidadeID);
        Proc.Status = Service.ObterStatus(Proc.RefIDs.StatusID);
        Proc.Tipo = Service.ObterTipo(Proc.RefIDs.TipoID);

        Proc.Partes = Service.ObterPartesDoProcesso(Proc.RegistroID);
        Proc.Audiencias = Service.ObterAudienciasDoProcesso(Proc.RegistroID);
        Proc.Pedidos = Service.ObterPedidosDoProcesso(Proc.RegistroID);

        Proc.Arquivos = Service.ObterArquivosDoProcesso(Proc.RegistroID);
        return Proc;

    }

    public ProcessoRef ObterProcessoRef(int ProcessoID)
    {
        return Service.ObterProcessoRef(ProcessoID);
    }

    public RetornoDeOperacao<RegistroDeArquivo> SalvarArquivo(ProcessoRef Processo, IFormFile Arquivo, int OperadorID)
    {
        using var Trans = IniciarTransacao(Service);
        var Ret = SalvarArquivo(Processo.ClienteID, Arquivo, OperadorID, false);
        if (!Ret)
        {
            Trans.Cancelar();
            return Ret;
        }


        var RetMap = Service.MapearArquivo(Processo.RegistroID, Ret.Retorno.RegistroID);
        if (!RetMap)
        {
            Trans.Cancelar();
            return RetMap.ToRetornoDeOperacaoException<RegistroDeArquivo>();
        }

        Trans.Confirmar();
        return Ret;
    }

    public ArquivoInfo ObterArquivo(int ArquivoID)
    {
        return Service.ObterArquivoInfoPeloID(ArquivoID);
    }

    public ProcessoRef ObterProcessoRefPeloArquivo(int ArquivoRegistroID)
    {
        return Service.ObterProcessoRefPeloArquivo(ArquivoRegistroID);
    }

    public Arquivo ObterArquivoDoStorage(ArquivoInfo Arquivo)
    {

        return Service.ObterArquivoDoStorage(Arquivo);

    }

    public RetornoDeOperacao<Processo> AtualizarProcesso(Processo ProcessoAtual, Processo ProcessoAlterado)
    {

        ProcessoAtual.Numero = ProcessoAlterado.Numero;
        ProcessoAtual.Departamento = ProcessoAlterado.Departamento;
        ProcessoAtual.FuncaoExercida = ProcessoAlterado.FuncaoExercida;
        ProcessoAtual.Gerente = ProcessoAlterado.Gerente;
        ProcessoAtual.ValorDaCausa = ProcessoAlterado.ValorDaCausa;
        ProcessoAtual.Motivos = ProcessoAlterado.Motivos;
        ProcessoAtual.Comarca = ProcessoAlterado.Comarca;
        ProcessoAtual.Vara = ProcessoAlterado.Vara;
        ProcessoAtual.Partes = ProcessoAlterado.Partes;
        ProcessoAtual.Pedidos = ProcessoAlterado.Pedidos;
        ProcessoAtual.Audiencias = ProcessoAlterado.Audiencias;
        ProcessoAtual.Andamento = ProcessoAlterado.Andamento;

        ProcessoAtual.SetRefIDs(ProcessoAlterado.RefIDs);

        using var Trans = IniciarTransacao(Service);
        var RetProc = Service.SalvarProcesso(ProcessoAtual);
        if (!RetProc)
        {
            Trans.Cancelar();
            Log.AddVar("Processo", ProcessoAtual).ToError(RetProc.Exception, $"Erro Salvando os dados do processo no banco.");
            return RetProc.ToRetornoDeOperacaoException<Processo>();
        }

        var RetPartes = Service.SalvarPartes(ProcessoAtual);
        if (!RetPartes)
        {
            Trans.Cancelar();
            Log.AddVar("Processo", ProcessoAtual).ToError(RetProc.Exception, $"Erro Salvando as partes do processo no banco.");
            return RetPartes.ToRetornoDeOperacaoException<Processo>();
        }

        var RetPedidos = Service.SalvarPedidos(ProcessoAtual);
        if (!RetPedidos)
        {
            Trans.Cancelar();
            Log.AddVar("Processo", ProcessoAtual).ToError(RetProc.Exception, $"Erro Salvando os pedidos do processo no banco.");
            return RetPedidos.ToRetornoDeOperacaoException<Processo>();
        }

        var RetAudiencias = Service.SalvarAudiencias(ProcessoAtual);
        if (!RetAudiencias)
        {
            Trans.Cancelar();
            Log.AddVar("Processo", ProcessoAtual).ToError(RetProc.Exception, $"Erro Salvando as audiências do processo no banco.");
            return RetAudiencias.ToRetornoDeOperacaoException<Processo>();
        }

        Trans.Confirmar();
        Log.AddVar("Processo", ProcessoAtual).ToDebug($"Processo #{ProcessoAtual.RegistroID:ProcessoID} atualizado e salvo corretamente.");

        return new RetornoDeOperacao<Processo>(ProcessoAtual);
    }

    public ProcessoDeListagem[] ObterProcessosDeListagem(int ClienteID)
    {
        return Service.ObterProcessosDeListagem(ClienteID);
    }

    public LicenciamentoOperadores ObterLicenciamentoDeOperadores(int ClienteID)
    {

        using var CN = IniciarConexaoDeLote();

        var OperadoresDoCliente = Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ObterOperadorsComPermissoesDoCliente(ClienteID);

        var OperadoresDoModulo = OperadoresDoCliente.Where(x => x.Permissoes.Any(y => y.Equals(PERMISSAO_DE_MODULO)) && !x.Proibicoes.Any(z => z.Equals(PERMISSAO_DE_MODULO)));
        var OperadoresValidos = OperadoresDoModulo.Where(x => x.ClasseDeAcesso <= ClassesDeAcesso.NORMAL);

        var Configs = Service.ObterConfigsDoCliente(ClienteID);

        var Ret = new LicenciamentoOperadores()
        {
            EmUso = OperadoresValidos.Count(),
            Totais = Configs.LicOperadores
        };


        return Ret;

    }

    public PerfilDeOperador ObterPerfilDeOperador(int PerfilID)
    {

        return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ObterPerfilDeOperadoresPeloID(PerfilID, "Juridico");

    }

    public RetOk AlterarPermissaoDoPerfil(PerfilDeOperador Perfil, string Permissao, bool Habilidada)
    {
        return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().AlterarPermissaoDoPerfil(Perfil, Permissao, Habilidada);

    }

    public RetOk AlterarPerfilDeOperador(PerfilDeOperador Perfil)
    {
        return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().AlterarPerfilDeOperador(Perfil);
    }

    public RetornoDeOperacao<DefinicoesDeOperador> CadastrarOperador(NovoOperador Operador)
    {
        var Permissoes = new ModuloSource().ObterListaDePermissoes();

        var Distintos = Operador.Permissoes.Except(Permissoes.Select(x => x.Permissao)).ToList();
        var DistintosProibicoes = Operador.Proibicoes.Except(Permissoes.Select(x => x.Permissao)).ToArray();

        if (DistintosProibicoes.Any()) Distintos.AddRange(DistintosProibicoes);

        Distintos = Distintos.Distinct().ToList();

        if (Distintos.Any())
        {
            if (Distintos.Count == 1)
            {
                return new RetornoDeOperacao<DefinicoesDeOperador>(new ERPWStatusException(400, $"A permissão: '{Distintos[0]}' não é uma permissão válida do módulo."));
            }

            return new RetornoDeOperacao<DefinicoesDeOperador>(new ERPWStatusException(400, $"As permissões: '{string.Join(',', Distintos.ToArray())}' não são permissões válidas do módulo."));

        }

        if (!Operador.Permissoes.Any(x => x.Equals("juridico-operador")))
        {
            var Ps = Operador.Permissoes.ToList();
            Ps.Insert(0, "juridico-operador");
            Operador.Permissoes = Ps.ToArray();
        }

        Operador.HomePage = "/juridico/";

        return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().CadastrarOperador(Operador);
    }

    public RetOk ExcluirPerfilDeOperador(PerfilDeOperador Perfil)
    {
        return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ExcluirPerfilDeOperador(Perfil);
    }

    public DefinicoesDeOperador[] ObterDefinicoesDeOperadoresDoModulo(int ClienteID)
    {
        return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ObterDefinicoesDeOperadores(ClienteID, "Juridico");
    }

    public Associacao ObterAssociacaoDoOperador(int OperadorID, int ClienteID)
    {
        return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ObterAssociacaoDoOperadro(OperadorID, ClienteID);
    }

    public RetOk ValidarEmailDeUsername(string Email, int OperadorID)
    {
        return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().ValidarUsername(Email, OperadorID);
    }

    public RetornoDeOperacao<DefinicoesDeOperador> SalvarOperador(int ClienteID, OperadorDeModulo DadosDeEdicao, DefinicoesDeOperador OperadorDefs)
    {
        var CurrentPermissoes = OperadorDefs.Operador.Permissoes.ToList();
        var CurrentProibicoes = OperadorDefs.Operador.Proibicoes.ToList();

        var PermissoesDoModulo = new ModuloSource().ObterListaDePermissoes();

        CurrentPermissoes.RemoveAll(x => PermissoesDoModulo.Any(y => y.Permissao.Equals(x, StringComparison.OrdinalIgnoreCase)));
        CurrentProibicoes.RemoveAll(x => PermissoesDoModulo.Any(y => y.Permissao.Equals(x, StringComparison.OrdinalIgnoreCase)));

        CurrentPermissoes.Add("juridico-operador");
        CurrentPermissoes.AddRange(DadosDeEdicao.Permissoes);
        CurrentProibicoes.AddRange(DadosDeEdicao.Proibicoes);

        OperadorDefs.Operador.Permissoes = CurrentPermissoes.ToArray();
        OperadorDefs.Operador.Proibicoes = CurrentProibicoes.ToArray();

        OperadorDefs.Operador.Nome = DadosDeEdicao.Nome.PCase();
        OperadorDefs.OperadorInfo.Bloqueado = DadosDeEdicao.Bloqueado;

        var EmailRedefinido = !OperadorDefs.Email.Equals(DadosDeEdicao.Email, StringComparison.OrdinalIgnoreCase);
        return Sistema.Aplicacoes.ObterAplicacao<IIDentidadesApp>().SalvarOperador(ClienteID, OperadorDefs.Operador, OperadorDefs.OperadorInfo.Bloqueado, DadosDeEdicao.Email, DadosDeEdicao.PerfilID, EmailRedefinido, "Recall");

    }


    public Tipo[] ObterTiposProcDoCliente(int ClienteID)
    {
        return Service.ObterTiposDoCliente(ClienteID);
    }

    public RetOk SalvarTipoProc(Tipo Tipo)
    {
        if (Tipo.ClienteID <= 0)
        {
            throw new ERPException("Cliente ID não definido ou inválido");
        }

        if (Tipo.RegistroID > 0)
        {
            var RetProp = ConfirmarPropriedade(Service.ObterTipo(Tipo.RegistroID), Tipo.ClienteID, "Tipo");
            if (!RetProp)
            {
                return RetProp;
            }
        }

        var R = new Regex(@"^#[0-9a-f]{6}$");
        if (!R.IsMatch(Tipo.TagBgColor!))
        {
            return new RetOk(new ERPWStatusException(400, "A cor da propriedade 'TagBgColor' deve ser uma cor rgb no formato hexadecimal ex. #ff0000", true));
        }

        if (!R.IsMatch(Tipo.TagFgColor!))
        {
            return new RetOk(new ERPWStatusException(400, "A cor da propriedade 'TagFgColor' deve ser uma cor rgb no formato hexadecimal ex. #ff0000", true));
        }

        Tipo.Nome = Tipo.Nome.PCase();

        return Service.SalvarTipo(Tipo);
    }

    public RetornoDeOperacao<Tipo> ExcluirTipo(int TipoID, int ClienteID)
    {
        if (ClienteID <= 0)
        {
            throw new ERPException("Cliente ID não definido ou inválido");
        }

        using var BDCn = IniciarLoteConexao(Service);

        var CurrentStatus = Service.ObterTipo(TipoID);
        if (CurrentStatus is null)
        {
            return new RetornoDeOperacao<Tipo>(new ERPNotFoundException("Tipo não encontrada"));
        }

        var RetProp = ConfirmarPropriedade(CurrentStatus, ClienteID, "Tipo");
        if (!RetProp)
        {
            return RetProp.ToRetornoDeOperacaoException<Tipo>();
        }

        var RetDel = Service.ExcluirTipo(TipoID);
        if (!RetDel)
        {
            return new RetornoDeOperacao<Tipo>(new UIERPException("Ocorreu um erro excluindo o Tipo", "Ocorreu um erro excluindo a Status", RetDel.Exception));
        }

        return new RetornoDeOperacao<Tipo>(CurrentStatus);

    }

    public bool ChecarSeExiste(string Numero, int ClienteID)
    {
        return Service.ChecarSeExiste(Numero, ClienteID);

    }


    #region Natureza Jurídica

    public NaturezaJuridica[] ObterNaturezasJuridicasDoCliente(int ClienteID)
    {
        return Service.ObterNaturezasJuridicasDoCliente(ClienteID);

    }

    public RetOk SalvarNaturezaJuridica(NaturezaJuridica NaturezaJuridica)
    {

        if (NaturezaJuridica.ClienteID <= 0)
        {
            throw new ERPException("Cliente ID não definido ou inválido");
        }

        if (NaturezaJuridica.RegistroID > 0)
        {
            var RetProp = ConfirmarPropriedade(Service.ObterNaturezaJuridica(NaturezaJuridica.RegistroID), NaturezaJuridica.ClienteID, "Natureza Jurídica");
            if (!RetProp)
            {
                return RetProp;
            }
        }

        var R = new Regex(@"^#[0-9a-f]{6}$");
        if (!R.IsMatch(NaturezaJuridica.TagBgColor!))
        {
            return new RetOk(new ERPWStatusException(400, "A cor da propriedade 'TagBgColor' deve ser uma cor rgb no formato hexadecimal ex. #ff0000", true));
        }

        if (!R.IsMatch(NaturezaJuridica.TagFgColor!))
        {
            return new RetOk(new ERPWStatusException(400, "A cor da propriedade 'TagFgColor' deve ser uma cor rgb no formato hexadecimal ex. #ff0000", true));
        }

        NaturezaJuridica.Nome = NaturezaJuridica.Nome.PCase();

        return Service.SalvarNaturezaJuridica(NaturezaJuridica);
    }

    public RetornoDeOperacao<NaturezaJuridica> ExcluirNaturezaJuridica(int RegistroID, int ClienteID)
    {

        if (ClienteID <= 0)
        {
            throw new ERPException("Cliente ID não definido ou inválido");
        }

        using var BDCn = IniciarLoteConexao(Service);

        var CurNatureza = Service.ObterNaturezaJuridica(RegistroID);
        if (CurNatureza is null)
        {
            return new RetornoDeOperacao<NaturezaJuridica>(new ERPNotFoundException("Natureza jurídica não encontrada"));
        }

        var RetProp = ConfirmarPropriedade(CurNatureza, ClienteID, "Natureza Jurídica");
        if (!RetProp)
        {
            return RetProp.ToRetornoDeOperacaoException<NaturezaJuridica>();
        }

        var RetDel = Service.ExcluirNaturezaJuridica(RegistroID);
        if (!RetDel)
        {
            return new RetornoDeOperacao<NaturezaJuridica>(new UIERPException("Ocorreu um erro excluindo a natureza jurídica", "Ocorreu um erro excluindo a natureza jurídica", RetDel.Exception));
        }

        return new RetornoDeOperacao<NaturezaJuridica>(CurNatureza);

    }

    #endregion

    #region Unidades

    public Unidade[] ObterUnidadesDoCliente(int ClienteID)
    {
        return Service.ObterUnidadesDoCliente(ClienteID);
    }

    public RetOk SalvarUnidade(Unidade Unidade)
    {
        if (Unidade.ClienteID <= 0)
        {
            throw new ERPException("Cliente ID não definido ou inválido");
        }

        if (Unidade.RegistroID > 0)
        {
            var RetProp = ConfirmarPropriedade(Service.ObterUnidade(Unidade.RegistroID), Unidade.ClienteID, "Natureza Jurídica");
            if (!RetProp)
            {
                return RetProp;
            }
        }

        Unidade.Nome = Unidade.Nome.PCase();

        return Service.SalvarUnidade(Unidade);
    }

    public RetornoDeOperacao<Unidade> ExcluirUnidade(int UnidadeID, int ClienteID)
    {

        if (ClienteID <= 0)
        {
            throw new ERPException("Cliente ID não definido ou inválido");
        }

        using var BDCn = IniciarLoteConexao(Service);

        var CurUnidade = Service.ObterUnidade(UnidadeID);
        if (CurUnidade is null)
        {
            return new RetornoDeOperacao<Unidade>(new ERPNotFoundException("Unidade não encontrada"));
        }

        var RetProp = ConfirmarPropriedade(CurUnidade, ClienteID, "Unidade");
        if (!RetProp)
        {
            return RetProp.ToRetornoDeOperacaoException<Unidade>();
        }

        var RetDel = Service.ExcluirUnidade(UnidadeID);
        if (!RetDel)
        {
            return new RetornoDeOperacao<Unidade>(new UIERPException("Ocorreu um erro excluindo a unidade", "Ocorreu um erro excluindo a unidade", RetDel.Exception));
        }

        return new RetornoDeOperacao<Unidade>(CurUnidade);

    }

    #endregion

    #region Status

    public Status[] ObterStatusDoCliente(int ClienteID)
    {
        return Service.ObterStatusDoCliente(ClienteID);

    }

    public RetOk SalvarStatus(Status Status)
    {
        if (Status.ClienteID <= 0)
        {
            throw new ERPException("Cliente ID não definido ou inválido");
        }

        if (Status.RegistroID > 0)
        {
            var RetProp = ConfirmarPropriedade(Service.ObterStatus(Status.RegistroID), Status.ClienteID, "Status");
            if (!RetProp)
            {
                return RetProp;
            }
        }

        var R = new Regex(@"^#[0-9a-f]{6}$");
        if (!R.IsMatch(Status.TagBgColor!))
        {
            return new RetOk(new ERPWStatusException(400, "A cor da propriedade 'TagBgColor' deve ser uma cor rgb no formato hexadecimal ex. #ff0000", true));
        }

        if (!R.IsMatch(Status.TagFgColor!))
        {
            return new RetOk(new ERPWStatusException(400, "A cor da propriedade 'TagFgColor' deve ser uma cor rgb no formato hexadecimal ex. #ff0000", true));
        }

        Status.Nome = Status.Nome.PCase();

        return Service.SalvarStatus(Status);
    }

    public RetornoDeOperacao<Status> ExcluirStatus(int StatusID, int ClienteID)
    {

        if (ClienteID <= 0)
        {
            throw new ERPException("Cliente ID não definido ou inválido");
        }

        using var BDCn = IniciarLoteConexao(Service);

        var CurrentStatus = Service.ObterStatus(StatusID);
        if (CurrentStatus is null)
        {
            return new RetornoDeOperacao<Status>(new ERPNotFoundException("Status não encontrada"));
        }

        var RetProp = ConfirmarPropriedade(CurrentStatus, ClienteID, "Status");
        if (!RetProp)
        {
            return RetProp.ToRetornoDeOperacaoException<Status>();
        }

        var RetDel = Service.ExcluirStatus(StatusID);
        if (!RetDel)
        {
            return new RetornoDeOperacao<Status>(new UIERPException("Ocorreu um erro excluindo o Status", "Ocorreu um erro excluindo a Status", RetDel.Exception));
        }

        return new RetornoDeOperacao<Status>(CurrentStatus);

    }

    #endregion

    #region Probabilidades

    public Probabilidade[] ObterProbabilidadesDoCliente(int ClienteID)
    {
        return Service.ObterProbabilidadesDoCliente(ClienteID);

    }

    public RetOk SalvarProbabilidade(Probabilidade Probabilidade)
    {
        if (Probabilidade.ClienteID <= 0)
        {
            throw new ERPException("Cliente ID não definido ou inválido");
        }

        if (Probabilidade.RegistroID > 0)
        {
            var RetProp = ConfirmarPropriedade(Service.ObterProbabilidade(Probabilidade.RegistroID), Probabilidade.ClienteID, "Probabilidade");
            if (!RetProp)
            {
                return RetProp;
            }
        }

        var R = new Regex(@"^#[0-9a-f]{6}$");
        if (!R.IsMatch(Probabilidade.TagBgColor!))
        {
            return new RetOk(new ERPWStatusException(400, "A cor da propriedade 'TagBgColor' deve ser uma cor rgb no formato hexadecimal ex. #ff0000", true));
        }

        if (!R.IsMatch(Probabilidade.TagFgColor!))
        {
            return new RetOk(new ERPWStatusException(400, "A cor da propriedade 'TagFgColor' deve ser uma cor rgb no formato hexadecimal ex. #ff0000", true));
        }

        Probabilidade.Nome = Probabilidade.Nome.PCase();

        return Service.SalvarProbabilidade(Probabilidade);
    }

    public RetornoDeOperacao<Probabilidade> ExcluirProbabilidade(int ProbabilidadeID, int ClienteID)
    {

        if (ClienteID <= 0)
        {
            throw new ERPException("Cliente ID não definido ou inválido");
        }

        using var BDCn = IniciarLoteConexao(Service);

        var CurrentProbabilidade = Service.ObterProbabilidade(ProbabilidadeID);
        if (CurrentProbabilidade is null)
        {
            return new RetornoDeOperacao<Probabilidade>(new ERPNotFoundException("Probabilidade não encontrada"));
        }

        var RetProp = ConfirmarPropriedade(CurrentProbabilidade, ClienteID, "Probabilidade");
        if (!RetProp)
        {
            return RetProp.ToRetornoDeOperacaoException<Probabilidade>();
        }

        var RetDel = Service.ExcluirProbabilidade(ProbabilidadeID);
        if (!RetDel)
        {
            return new RetornoDeOperacao<Probabilidade>(new UIERPException("Ocorreu um erro excluindo a Probabilidade", "Ocorreu um erro excluindo a probabilidade", RetDel.Exception));
        }

        return new RetornoDeOperacao<Probabilidade>(CurrentProbabilidade);

    }

    #endregion

    #region ResultadoProcessuals

    public ResultadoProcessual[] ObterResultadosProcessuaisDoCliente(int ClienteID)
    {
        return Service.ObterResultadosProcessuaisDoCliente(ClienteID);

    }

    public RetOk SalvarResultadoProcessual(ResultadoProcessual ResultadoProcessual)
    {
        if (ResultadoProcessual.ClienteID <= 0)
        {
            throw new ERPException("Cliente ID não definido ou inválido");
        }

        if (ResultadoProcessual.RegistroID > 0)
        {
            var RetProp = ConfirmarPropriedade(Service.ObterResultadoProcessual(ResultadoProcessual.RegistroID), ResultadoProcessual.ClienteID, "ResultadoProcessual");
            if (!RetProp)
            {
                return RetProp;
            }
        }

        var R = new Regex(@"^#[0-9a-f]{6}$");
        if (!R.IsMatch(ResultadoProcessual.TagBgColor!))
        {
            return new RetOk(new ERPWStatusException(400, "A cor da propriedade 'TagBgColor' deve ser uma cor rgb no formato hexadecimal ex. #ff0000", true));
        }

        if (!R.IsMatch(ResultadoProcessual.TagFgColor!))
        {
            return new RetOk(new ERPWStatusException(400, "A cor da propriedade 'TagFgColor' deve ser uma cor rgb no formato hexadecimal ex. #ff0000", true));
        }

        ResultadoProcessual.Nome = ResultadoProcessual.Nome.PCase();

        return Service.SalvarResultadoProcessual(ResultadoProcessual);
    }

    public RetornoDeOperacao<ResultadoProcessual> ExcluirResultadoProcessual(int ResultadoProcessualID, int ClienteID)
    {

        if (ClienteID <= 0)
        {
            throw new ERPException("Cliente ID não definido ou inválido");
        }

        using var BDCn = IniciarLoteConexao(Service);

        var CurrentResultadoProcessual = Service.ObterResultadoProcessual(ResultadoProcessualID);
        if (CurrentResultadoProcessual is null)
        {
            return new RetornoDeOperacao<ResultadoProcessual>(new ERPNotFoundException("Resultado Processual não encontrado"));
        }

        var RetProp = ConfirmarPropriedade(CurrentResultadoProcessual, ClienteID, "ResultadoProcessual");
        if (!RetProp)
        {
            return RetProp.ToRetornoDeOperacaoException<ResultadoProcessual>();
        }

        var RetDel = Service.ExcluirResultadoProcessual(ResultadoProcessualID);
        if (!RetDel)
        {
            return new RetornoDeOperacao<ResultadoProcessual>(new UIERPException("Ocorreu um erro excluindo o Resultado Processual", "Ocorreu um erro excluindo o Resultado processual", RetDel.Exception));
        }

        return new RetornoDeOperacao<ResultadoProcessual>(CurrentResultadoProcessual);

    }

    #endregion

    #region Implementation of INomeIndexSource<in TiposObjetosJuridicos>

    public IReadOnlyObjetoNomeIndex ObterObjeto(TiposObjetosJuridicos ObjetoTipo, int RegistroID)
    {
        return ObjetoTipo switch
        {
            TiposObjetosJuridicos.NATUREZA_JURIDICA => _CacheControl.ObterNaturezaJuridica(RegistroID, Service.ObterNaturezasJuridicasDoCliente, Service.ObterNaturezaJuridica),
            TiposObjetosJuridicos.UNIDADE => _CacheControl.ObterUnidade(RegistroID, Service.ObterUnidadesDoCliente, Service.ObterUnidade),
            TiposObjetosJuridicos.PROBABILIDADE => _CacheControl.ObterProbabilidade(RegistroID, Service.ObterProbabilidadesDoCliente, Service.ObterProbabilidade),
            TiposObjetosJuridicos.RESULTADO_PROCESSUAL => _CacheControl.ObterResultadoProcessual(RegistroID, Service.ObterResultadosProcessuaisDoCliente, Service.ObterResultadoProcessual),
            TiposObjetosJuridicos.STATUS => _CacheControl.ObterStatus(RegistroID, Service.ObterStatusDoCliente, Service.ObterStatus),
            TiposObjetosJuridicos.TIPO => _CacheControl.ObterTipo(RegistroID, Service.ObterTiposDoCliente, Service.ObterTipo),
            _ => throw new NotSupportedException($"O método {nameof(ObterObjeto)} da classe {nameof(JuridicoAPP)} não suporta a criação do objeto do tipo '{ObjetoTipo}'.")
        };
    }

    public OT ObterObjeto<OT>(TiposObjetosJuridicos ObjetoTipo, int RegistroID) where OT : IReadOnlyObjetoNomeIndex
    {
        return (OT)ObterObjeto(ObjetoTipo, RegistroID);
    }

    #endregion

    public async Task<RetornoDeOperacao<byte[]>> GerarRelatorioDeProcessos(int ClienteID, Models.Request.ParametrosDeRelatorioJuridico Args)
    {
        var Procs = Service.ObterProcessosDeListagem(ClienteID);



        if (!Args.Processo.Equals("~")) Procs = Procs.Where(x => x.Numero.Contains(Args.Processo, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (!Args.Parte.Equals("~")) Procs = Procs.Where(x => x.Comarca.Contains(Args.Parte, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (!Args.Comarca.Equals("~")) Procs = Procs.Where(x => x.Comarca.Contains(Args.Comarca, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (!Args.Natureza.Equals("~"))
        {
            var Naturezas = Service.ObterNaturezasJuridicasDoCliente(ClienteID);
            var Nat = Naturezas.FirstOrDefault(x => x.Nome.Equals(Args.Natureza));
            if (Nat is not null) Procs = Procs.Where(x => x.RefIDs.NaturezaID.Equals(Nat.RegistroID)).ToArray();
        }
        if (!Args.ValorCausa.Equals("~"))
        {
            if (Args.ValorCausa.StartsWith("R$")) ;
            var CI = new CultureInfo("PT-br");
            if (Args.ValorCausa.StartsWith("R$ "))
            {
                Procs = Procs.Where(x => x.ValorDaCausa.ToString("c", CI).StartsWith(Args.ValorCausa, StringComparison.OrdinalIgnoreCase)).ToArray();
            } else
            {
                Procs = Procs.Where(x => x.ValorDaCausa.ToString("c", CI).Contains(Args.ValorCausa, StringComparison.OrdinalIgnoreCase)).ToArray();
            }

        }

        if (!Args.Unidade.Equals("~"))
        {
            var Unidades = Service.ObterUnidadesDoCliente(ClienteID);
            var Unidade = Unidades.FirstOrDefault(x => x.Nome.Equals(Args.Unidade, StringComparison.OrdinalIgnoreCase));
            if (Unidade is not null) Procs = Procs.Where(x => x.RefIDs.UnidadeID.Equals(Unidade.RegistroID)).ToArray();
        }

        if (!Args.Probabilidade.Equals("~"))
        {
            var Probs = Service.ObterProbabilidadesDoCliente(ClienteID);
            var Prob = Probs.FirstOrDefault(x => x.Nome.Equals(Args.Probabilidade));
            if (Prob is not null) Procs = Procs.Where(x => x.RefIDs.ProbabilidadeID.Equals(Prob.RegistroID)).ToArray();
        }
        if (!Args.Resultado.Equals("~"))
        {
            var Results = Service.ObterResultadosProcessuaisDoCliente(ClienteID);
            var Result = Results.FirstOrDefault(x => x.Nome.Equals(Args.Resultado));
            if (Result is not null) Procs = Procs.Where(x => x.RefIDs.ResultadoProcessualID.Equals(Result.RegistroID)).ToArray();
        }


        if (!Args.Ordenacao.IsNullOrEmpty())
        {
            switch (Args.Ordenacao.ToLowerInvariant())
            {
                case "parte":
                case "nome":
                    Procs = Procs.OrderBy(x => x.Partes.First().Nome).ToArray();
                    break;
                case "comarca":
                    Procs = Procs.OrderBy(x => x.Comarca.Ou(string.Empty)).ToArray();
                    break;
                case "natureza":
                    Procs = Procs.OrderBy(x => SafeString(this.ObterObjeto(TiposObjetosJuridicos.NATUREZA_JURIDICA, x.RefIDs.NaturezaID))).ToArray();
                    break;
                case "valor":
                    Procs = Procs.OrderBy(x => x.ValorDaCausa).ToArray();
                    break;
                case "unidade":
                    Procs = Procs.OrderBy(x => SafeString(this.ObterObjeto(TiposObjetosJuridicos.UNIDADE, x.RefIDs.UnidadeID))).ToArray();
                    break;
                case "probabilidade":
                    Procs = Procs.OrderBy(x => SafeString(this.ObterObjeto(TiposObjetosJuridicos.UNIDADE, x.RefIDs.ProbabilidadeID))).ToArray();
                    break;
                case "resultado":
                    Procs = Procs.OrderBy(x => SafeString(this.ObterObjeto(TiposObjetosJuridicos.RESULTADO_PROCESSUAL, x.RefIDs.ResultadoProcessualID))).ToArray();
                    break;
                default:
                    Procs = Procs.OrderBy(x => x.Numero).ToArray();
                    break;
            }
        }


        var Buider = new ReportBuilder(Procs, this);
        var Html = Buider.GerarHtml();

        var Configs = Sistema.APIsConfigs.FirstOrDefault(x => x.APINome.Equals("PDF2API", StringComparison.OrdinalIgnoreCase)).APIConfigs;

        var EndPoint = Configs.GetValue<string>("EndPointHtml");
        var APIToken = Configs.GetValue<string>("Authorization");
        var Margens = Configs.GetValue<double>("MargemInchs");
        var EndPointGerar = new Uri(EndPoint);

        var JRequest = new
        {
            html = Html,
            printBackground = true,
            inline = false,
            options = new
            {
                landscape = true,
                height = 11,
                width = 8.5,
                marginTop = Margens,
                marginBottom = Margens,
                marginLeft = Margens,
                marginRight = Margens
            }
        };


        var Params = JsonConvert.SerializeObject(JRequest);
        var RI = new JsonRequestInfo(EndPointGerar, HttpPostMetodos.POST, Params);
        RI.Headers.Add("Authorization", APIToken);

        Log.Information("Requisitando Conversão do relatório em PDF de API2PDF.com");

        var Ret = EndPointGerar.Post(RI);
        if (!Ret.Sucesso)
        {
            Log.AddVar("Request", JRequest).Error(Ret.Exception, "Ocorreu um erro gerando o pdf através da api api2pdf");
            return Ret.To<byte[]>();
        }



        Uri EndPointGet = null;
        try
        {
            var J = JObject.Parse(Ret.Retorno);
            EndPointGet = new Uri(J.Value<string>("FileUrl"));

            Log.AddVar("PDF EndPoint", EndPointGet.ToString())
                .Information("Requisitando o arquivo PDF de API2PDF.com");

            using HttpClient client = new HttpClient();
            await using Stream streamToReadFrom = await client.GetStreamAsync(EndPointGet);

            using var MS = new MemoryStream();
            // streamToReadFrom.Position = 0;
            await streamToReadFrom.CopyToAsync(MS);

            return new RetornoDeOperacao<byte[]>(MS.ToArray());
        } catch (Exception e)
        {
            Log.AddVar("Request", JRequest)
                .AddVar("Url PDF", EndPointGet?.ToString()).Error(e, "Ocorreu um erro obtendo o pdf gerado através da api api2pdf");

            return Ret.To<byte[]>();
        }
    }

    private string SafeString(IReadOnlyObjetoNomeIndex Obj)
    {
        return (Obj is null)
            ? string.Empty
            : Obj.Nome;
    }
}