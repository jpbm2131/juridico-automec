using Pnukee.ERP.ErpMec.Recall.Data.Fillers;
using Pnukee.ERP.ErpMec.Recall.Data.SaverSets;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data
{
    internal partial class RecallDSvc
    {
        public RetOk SalvarStatusDoObjeto(IObjetoIndexado Objeto, Enum Status)
        {
            string Tabela = null;
            string CampoID = null;
            var CampoStatus = "status";

            switch (Objeto.GetType().Name)
            {
                case nameof(ListaDeRecall):
                case nameof(ListaDeRecallAgregada):
                    Tabela = "recall_listas";
                    CampoID = "listaid";
                    break;
                case nameof(Veiculo):
                    Tabela = "recall_veiculos";
                    CampoID = "veiculoid";
                    break;
                case nameof(Proprietario):
                    Tabela = "recall_veiculos_proprietarios";
                    CampoID = "proprietarioid";
                    break;
                case nameof(RegistroDeTelefone):
                    Tabela = "recall_proprietarios_telefones";
                    CampoID = "telid";
                    break;
                case nameof(RegistroDeEmail):
                    Tabela = "recall_proprietarios_emails";
                    CampoID = "emailid";
                    break;
                case nameof(Convocacao):
                case nameof(ConvocacaoAgregada):
                    Tabela = "recall_convocacoes";
                    CampoID = "convocacaoid";
                    break;
                case nameof(Agendamento):
                    Tabela = "recall_agendamentos";
                    CampoID = "agendamentoid";
                    break;
            }

            return BDConector.ExecutarSQL(SQLProvRecall.SalvarStatusDoObjeto(Objeto.RegistroID, Convert.ToInt32(Status), Tabela, CampoStatus, CampoID));
        }

        public RetOk SalvarEnderecoDeProprietario(EnderecoDeProprietario Endereco)
        {
            return Salvar(new EnderecoDeProprietarioSaverSet(Endereco)).ToRetOk();
        }


        public RetOk SalvarTelefone(RegistroDeTelefone RegistroFone)
        {
            return Salvar(new TelefoneDeProprietarioSaverSet(RegistroFone)).ToRetOk();
        }

        public RetOk SalvarEmail(RegistroDeEmail RegistroEmail)
        {
            return Salvar(new EmailDeProprietarioSaverSet(RegistroEmail)).ToRetOk();
        }
        public RetOk SalvarVeiculo(Veiculo Veiculo)
        {
            return Salvar(new VeiculoSaverSet(Veiculo)).ToRetOk();
        }
        public RetOk SalvarProprietario(Proprietario Proprietario)
        {
            return Salvar(new ProprietarioSaverSet(Proprietario)).ToRetOk();
        }

        public int ObterVeiculoIDDaConvocacao(int ConvocacaoID)
        {
            return BDConector.ObterFlag<int>(SQLProvRecall.ObterVeiculoIDDaConvocacao(SQLBuilder, ConvocacaoID), 0);
        }

        public RetOk SalvarAgendamento(Agendamento Agendamento)
        {
            return Salvar(new AgendamentoSaverSet(Agendamento)).ToRetOk();
        }

        public Agendamento ObterAgendamento(int AgendamentoID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvRecall.ObterAgendamento(SQLBuilder, AgendamentoID));
            return new AgendamentoFiller(DP).ObterObjetoPopulado();

        }

        public RegistroDeLog[] ObterLogsDeAgendamento(int AgendamentoID)
        {
            using var DPAgendamentoLogs = new ADODataPackSource(BDConector, SQLProvRecall.ObterLogs(SQLBuilder, LogSources.AGENDAMENTO, new[] { AgendamentoID }));
            return RegistroDeLog.DoDataSource(DPAgendamentoLogs);

        }
    }
}
