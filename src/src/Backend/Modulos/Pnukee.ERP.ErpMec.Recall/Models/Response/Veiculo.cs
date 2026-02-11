using Mapster;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Auth;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response
{
    public class Veiculo : IResponseModel
    {
        public Veiculo(DTOs.Veiculo Veiculo, OperadorProvider OperadorProvider)
        {
            this.Proprietarios = Veiculo.Proprietarios.Select(x => new Proprietario(x, OperadorProvider)).ToArray();
            this.Status = new EnumInfo<DTOs.StatusDeVeiculo>((int)Veiculo.Status);
            this.Logs = Veiculo.Logs.Select(x => new LogModelo<DTOs.StatusDeVeiculo>(x, OperadorProvider)).ToArray();
            Veiculo.Adapt(this);
        }
        [AdaptIgnore]
        public LogModelo<StatusDeVeiculo>[] Logs { get; set; }

        public int RegistroID { get; set; }
        public string Chassi { get; set; }
        public string Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        [AdaptIgnore]
        public Proprietario[] Proprietarios { get; set; }
        [AdaptIgnore]
        public EnumInfo<DTOs.StatusDeVeiculo> Status { get; set; }


    }

    public class Endereco
    {
        public Endereco(DTOs.EnderecoDeProprietario Endereco)
        {
            Endereco.Adapt(this);
        }

        public string Logradouro { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string CEP { get; set; }
        public string UF { get; set; }
        public string Complemento { get; set; }
    }

    public class Contatos
    {
        public Contatos(DTOs.Contatos Contatos, OperadorProvider OperadorProvider)
        {
            this.Telefones = Contatos.Telefones.Select(x => new TelefoneModel(x, OperadorProvider)).ToArray();
            this.Emails = Contatos.Emails.Select(x => new EmailModel(x, OperadorProvider)).ToArray();
        }

        [AdaptIgnore]
        public TelefoneModel[] Telefones { get; set; }
        [AdaptIgnore]
        public EmailModel[] Emails { get; set; }
    }

    public class EmailModel
    {
        public EmailModel(RegistroDeEmail Email, OperadorProvider OperadorProvider)
        {
            this.Status = new EnumInfo<StatusDeEmailDeProprietario>((int)Email.Status);
            this.Logs = Email.Logs.Select(x => new LogModelo<StatusDeEmailDeProprietario>(x, OperadorProvider)).ToArray();
            Email.Adapt(this);
        }

        [AdaptIgnore]
        public LogModelo<StatusDeEmailDeProprietario>[] Logs { get; set; }

        public int RegistroID { get; set; }
        public string Email { get; set; }
        [AdaptIgnore]
        public EnumInfo<StatusDeEmailDeProprietario> Status { get; set; }

    }

    public class TelefoneModel
    {
        public TelefoneModel(RegistroDeTelefone Telefone, OperadorProvider OperadorProvider)
        {
            this.Telefone = Pnukee.Framework.Net.Cadastal.Contatos.Telefone.TryParse(Telefone.Telefone).ToString(true, true);
            this.Status = new EnumInfo<StatusDeTelefoneDeProprietario>((int)Telefone.Status);
            this.Logs = Telefone.Logs.Select(x => new LogModelo<StatusDeTelefoneDeProprietario>(x, OperadorProvider)).ToArray();
            Telefone.Adapt(this);
        }
        [AdaptIgnore]

        public LogModelo<StatusDeTelefoneDeProprietario>[] Logs { get; set; }

        public int RegistroID { get; set; }
        public string Telefone { get; set; }
        [AdaptIgnore]
        public EnumInfo<StatusDeTelefoneDeProprietario> Status { get; set; }
    }

    public class LogModelo<T> where T : Enum
    {

        public LogModelo(RegistroDeLog LogInfo, OperadorProvider OperadorProvider)
        {
            this.Data = LogInfo.Data;
            this.Log = LogInfo.Log;

            if (LogInfo.Status.HasValue)
            {
                this.Status = new EnumInfo<T>(LogInfo.Status.Value);
            }

            if (LogInfo.OperadorID > 0)
            {
                this.Operador = new NomeIndex(OperadorProvider.ObterOperador(LogInfo.OperadorID));
            }
        }

        public NomeIndex Operador { get; set; }

        public DateTime Data { get; set; }
        public string Log { get; set; }
        [AdaptIgnore]
        public EnumInfo<T> Status { get; set; }
    }
}
