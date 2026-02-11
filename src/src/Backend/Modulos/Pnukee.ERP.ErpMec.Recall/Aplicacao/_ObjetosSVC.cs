using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.ErpMec.Recall.Data.Factoryes;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.Aplicacao
{
    internal partial class RecallService
    {

        private RetOk SalvarProprietario(Proprietario Proprietario, StatusDeProprietario Status, int OperadorID)
        {

            using var Trans = Data.ObterBDConector().IniciarTransacao();

            var Ret = Data.SalvarProprietario(Proprietario);
            if (!Ret)
            {
                Trans.Cancelar();
                Log
                    .AddVar("Proprietario", Proprietario)
                    .ToError(Ret.Exception, $"Ocorreu um erro registrando o proprietario do veículo: #{Proprietario.RefIDs.VeiculoID:VeículoID}");
                return Ret;
            }

            var StatusManager = new StatusManager(this, Sistema.ObterLogManager());
            StatusManager.AlterarStatusDeProprietario(Proprietario, Status, OperadorID);

            if (Proprietario.Enderecos.SafeCount() > 0)
            {
                foreach (var Endereco in Proprietario.Enderecos)
                {
                    if (Endereco.EhValido)
                    {
                        Endereco.RefIDs.ProprietarioID = Proprietario.RegistroID;
                        var RetEnd = Data.SalvarEnderecoDeProprietario(Endereco);
                        if (!RetEnd)
                        {
                            Trans.Cancelar();
                            Log
                                .AddVar("Proprietario", Proprietario)
                                .AddVar("Endereço", Endereco)
                                .ToError(RetEnd.Exception, $"Ocorreu um erro registrando o endereço do proprietario do veículo: #{Proprietario.RefIDs.VeiculoID:VeículoID}");
                            return Ret;
                        }
                    }
                }
            }


            var RetContatos = this.SalvarContatosDoProprietario(Proprietario);
            if (!RetContatos)
            {
                Trans.Cancelar();
                Log
                    .AddVar("Proprietario", Proprietario)
                    .ToError(RetContatos.Exception, $"Ocorreu um erro registrando os contatos do proprietario do veículo: #{Proprietario.RefIDs.VeiculoID:VeículoID}");
                return Ret;
            }

            Trans.Confirmar();
            return new RetOk();

        }

        public RetOk SalvarProprietarioAtualizado(Proprietario Proprietario)
        {
            var RetornarStatus = Proprietario.RegistroID > 0;
            var Ret = this.SalvarProprietario(Proprietario, StatusDeProprietario.ATUALIZADO, 0);
            if (!RetornarStatus) return Ret;

            var StatusManager = new StatusManager(this, Sistema.ObterLogManager());
            Ret = StatusManager.AlterarStatusDeProprietario(Proprietario, StatusDeProprietario.PROCURANDO, 0);

            return Ret;

        }

        public RetOk SalvarProprietario(Proprietario Proprietario, int OperadorID)
        {
            return this.SalvarProprietario(Proprietario, StatusDeProprietario.LISTADO, OperadorID);
        }

        public Veiculo ObterVeiculoPeloID(int VeiculoID)
        {
            var Factory = new VeiculosFactory(Data, new ProprietariosFactory(Data));
            return Factory.ConstruirVeiculo(VeiculoID);
        }

        public ConvocacaoAgregada ObterConvocacao(int ConvocacaoID)
        {
            var Factory = new ConvocacaoFactory(Data, new VeiculosFactory(Data, new ProprietariosFactory(Data)));
            return Factory.ConstruirConvocacaoAgregada(ConvocacaoID);
        }

        public Agendamento ObterAgendamento(int AgendamentoID)
        {
            var Ret = Data.ObterAgendamento(AgendamentoID);
            if (Ret is null) return null;

            Ret.Logs = Data.ObterLogsDeAgendamento(AgendamentoID);
            return Ret;
        }
    }
}
