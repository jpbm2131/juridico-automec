using Pnukee.ERP.Core.BackEnd.Dados;
using Pnukee.ERP.Core.BackEnd.Sistema;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.ContatosResults;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.ErpMec.Recall.PesquisaProprietario;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD;
using Serilog;

namespace Pnukee.ERP.ErpMec.Recall.Aplicacao.Commands
{
    internal class AtualizarProprietarioCmd : CommandComResult<ResultadoDeAtualizacaoDeProprietario>
    {
        private readonly Sistema _Sistema;
        private readonly RecallService _Service;
        private readonly ConvocacaoAgregada _Convocacao;
        private readonly ILoggerManager _LogManager;
        private readonly BDConector _BDConector;

        public AtualizarProprietarioCmd(RecallService Service, ConvocacaoAgregada Convocacao)
        {
            _Sistema = Service.Sistema;
            _LogManager = _Sistema.ObterLogManager();
            _Service = Service;
            _Convocacao = Convocacao;
            _BDConector = ((Conectores)_Sistema.Conectores).BDConector;
            this.Log = _LogManager.CriarLogger("AtualizarProprietarioCmd");
        }

        private ILogger Log { get; set; }


        #region Overrides of CommandComResult<ResultadoDeAtualizacaoDeProprietario>

        protected override RetornoDeOperacao<ResultadoDeAtualizacaoDeProprietario> OnExecute()
        {
            var Veiculo = _Convocacao.Veiculo;

            if (Veiculo.ProprietarioAtualizado)
            {
                return new RetornoDeOperacao<ResultadoDeAtualizacaoDeProprietario>(new ResultadoDeAtualizacaoDeProprietario());
            }

            var PesquisaRet = this.PesquisarProprietarioDoVeiculo(Veiculo);
            if (!PesquisaRet)
            {
                return PesquisaRet.To<ResultadoDeAtualizacaoDeProprietario>();
            }

            var Pesquisa = PesquisaRet.Retorno;
            if (Pesquisa is null)
            {
                var RetFlag = _Service.MarcarAtualizacaoDeProprietarioDoVeiculo(Veiculo, false);
                if (!RetFlag)
                {
                    Log.AddVar("Dados da Consulta", Pesquisa)
                        .ToError(RetFlag.Exception, $"Ocorreu um erro efetuando o billing de pesquisa.");

                    return new RetornoDeOperacao<ResultadoDeAtualizacaoDeProprietario>(new ERPException("Ocorreu um erro efetuando o billing de pesquisa."));
                }

                return new RetornoDeOperacao<ResultadoDeAtualizacaoDeProprietario>(new ResultadoDeAtualizacaoDeProprietario()
                {
                    AtualizacaoProcessada = true,
                    SemDadosDePesquisa = true
                }); ;
            }

            using var Trans = _BDConector.IniciarTransacao();


            //! Registra a consulta
            var RetRegistroAPI = _Service.RegistrarDadosDaConsulta(Pesquisa.RetornosDeAPI);
            if (!RetRegistroAPI)
            {
                Trans.Cancelar();
                Log.AddVar("Dados da Consulta", PesquisaRet.Retorno)
                    .ToError(RetRegistroAPI.Exception, $"Ocorreu um erro registrando os resultados de consulta no banco de dados.");

                return new RetornoDeOperacao<ResultadoDeAtualizacaoDeProprietario>(new ERPException("Ocorreu um erro registrando os resultados de consulta no banco de dados.", RetRegistroAPI.Exception));
            }


            //! Salva o novo Proprietario

            var Prop = Pesquisa.Proprietario;
            Prop.RefIDs.VeiculoID = ((IObjetoIndexado)Veiculo).RegistroID;

            RegistroDeTelefone[] NovosTels = null;
            bool PropDuplicado = false;
            IEnumerable<Proprietario> ExistenteProps = null;

            if (Prop.UDoc is not null)
            {
                ExistenteProps = Veiculo.Proprietarios.Where(x => x.UDoc is not null && x.UDoc.Numero.SomenteNumeros().Equals(Prop.UDoc.Numero.SomenteNumeros())).ToArray();
                PropDuplicado = ExistenteProps.Any();

                if (PropDuplicado)
                {
                    NovosTels = Prop.Contatos.Telefones.Except(ExistenteProps.SelectMany(x => x.Contatos.Telefones)).ToArray();
                    if (NovosTels.SafeCount() > 0)
                    {
                        var PropFones = ExistenteProps.Last().Contatos.Telefones.ToList();
                        PropFones.AddRange(NovosTels);
                        ExistenteProps.Last().Contatos.Telefones = PropFones.ToArray();
                    }

                }


            }

            if (!PropDuplicado)
            {
                var RetProp = _Service.SalvarProprietarioAtualizado(Prop);
                if (!RetProp)
                {
                    Trans.Cancelar();
                    Log.AddVar("Dados da Consulta", Pesquisa)
                        .ToError(RetRegistroAPI.Exception, $"Ocorreu um erro o proprietario consultado no banco de dados.");

                    return new RetornoDeOperacao<ResultadoDeAtualizacaoDeProprietario>(new ERPException("Ocorreu um erro o proprietario consultado no banco de dados.", RetRegistroAPI.Exception));
                }
            } else
            {
                var RetProp = _Service.SalvarProprietarioAtualizado(ExistenteProps.Last());
                if (!RetProp)
                {
                    Trans.Cancelar();
                    Log.AddVar("Dados da Consulta", Pesquisa)
                        .ToError(RetRegistroAPI.Exception, $"Ocorreu um erro o proprietario consultado no banco de dados.");

                    return new RetornoDeOperacao<ResultadoDeAtualizacaoDeProprietario>(new ERPException("Ocorreu um erro o proprietario consultado no banco de dados.", RetRegistroAPI.Exception));
                }
            }

            //! Salva o Billing
            var Billings = Pesquisa.SaldosDeServices.Select((x) => new Billing()
            {
                ClienteID = _Convocacao.Recall.ClienteID,
                VeiculoID = Veiculo.RegistroID,
                Info = $"Pesquisa De {x.Tipo.ToNome()} via {x.ServiceName}",
                Custo = x.Custo,
                Data = DateTime.Now,
                Consolidado = true
            }).ToList();

            var BillingConsolidacao = new Billing()
            {
                ClienteID = _Convocacao.Recall.ClienteID,
                VeiculoID = Veiculo.RegistroID,
                Info = $"Pesquisa do veículo {Veiculo.RegistroID}",
                Consolidado = false,
                Custo = Billings.Sum(x => x.Custo),
                Data = DateTime.Now,
                Valor = _Service.ObterConfigsDoCliente(_Convocacao.Recall.ClienteID).ValorDaConsulta
            };

            Billings.Add(BillingConsolidacao);

            var RetBilling = _Service.RegistrarBillingsDePesquisa(Billings.ToArray());
            if (!RetBilling)
            {
                Trans.Cancelar();
                Log.AddVar("Dados da Consulta", Pesquisa)
                    .AddVar("Billings", Billings.ToArray())
                    .ToError(RetBilling.Exception, $"Ocorreu um erro efetuando o billing de pesquisa.");

                return new RetornoDeOperacao<ResultadoDeAtualizacaoDeProprietario>(new ERPException("Ocorreu um erro efetuando o billing de pesquisa.", RetRegistroAPI.Exception));
            }

            //! Atualiza o status do veículo
            var RetFlag1 = _Service.MarcarAtualizacaoDeProprietarioDoVeiculo(Veiculo, true);
            if (!RetFlag1)
            {
                Trans.Cancelar();
                Log.AddVar("Dados da Consulta", Pesquisa)
                    .ToError(RetFlag1.Exception, $"Ocorreu um erro efetuando o billing de pesquisa.");

                return new RetornoDeOperacao<ResultadoDeAtualizacaoDeProprietario>(new ERPException("Ocorreu um erro efetuando o billing de pesquisa.", RetRegistroAPI.Exception));
            }

            Trans.Confirmar();

            return new RetornoDeOperacao<ResultadoDeAtualizacaoDeProprietario>(new ResultadoDeAtualizacaoDeProprietario()
            {
                AtualizacaoProcessada = true
            });
        }



        private RetornoDeOperacao<PesquisaDeProprietario> PesquisarProprietarioDoVeiculo(Veiculo Veiculo)
        {
            var SvcPesquisa = new ProprietarioScanService(new LoggerManager(_LogManager.CriarLogger(string.Empty)), _Sistema.APIsConfigs);
            var Ret = SvcPesquisa.BuscarProprietarioDoChassi(Veiculo);

            if (!Ret)
            {
                Log.AddVar("Veiculo", Veiculo)
                    .ToError(Ret.Exception, $"Ocorreu um erro pesquisando o proprietário do {Veiculo.Chassi:chassi}");
                return Ret.To<PesquisaDeProprietario>();
            }

            if (!Ret.Retorno.RegistroLocalizado)
            {
                Log.AddVar("Veiculo", Veiculo)
                    .ToWarning($"A pesquisa de chassi não encontrou informações para o chassi.");

                return RetornoDeOperacao<PesquisaDeProprietario>.ObterRetornoNulo();
            }


            return Ret;
        }

        #endregion
    }
}
