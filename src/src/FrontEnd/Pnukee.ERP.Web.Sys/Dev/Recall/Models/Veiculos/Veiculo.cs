using System;
using Pnukee.ERP.Core.Responses.Models;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net.Cadastal.Docs;

namespace Pnukee.ERP.Web.Sys.Dev.Recall.Models
{
    public class Veiculo : ObjetoIndexado
    {
        public LogModelo<StatusDeVeiculo>[] Logs { get; set; }

        public string Chassi { get; set; }
        public string Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public Proprietario[] Proprietarios { get; set; }
        public StatusDeVeiculo Status { get; set; }
        public bool ProprietarioAtualizado { get; set; }
    }

    public class Proprietario : NomeIndex
    {
        public LogModelo<StatusDeProprietario>[] Logs { get; set; }
        public Contatos Contatos { get; set; }
        public Endereco[] Enderecos { get; set; }
        public UDoc UDoc { get; set; }
        public DateTime DataCadastro { get; set; }
        public StatusDeProprietario Status { get; set; }

    }

    public class Endereco
    {
        public string Logradouro { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string CEP { get; set; }
        public string UF { get; set; }
        public string Complemento { get; set; }
    }

    public class Contatos
    {
        public TelefoneModel[] Telefones { get; set; }
        public EmailModel[] Emails { get; set; }
    }

    public class EmailModel
    {
        public LogModelo<StatusDeEmailDeProprietario>[] Logs { get; set; }

        public int RegistroID { get; set; }
        public string Email { get; set; }
        public StatusDeEmailDeProprietario Status { get; set; }

    }

    public class TelefoneModel
    {
        public LogModelo<StatusDeTelefoneDeProprietario>[] Logs { get; set; }

        public int RegistroID { get; set; }
        public string Telefone { get; set; }

        public StatusDeTelefoneDeProprietario Status { get; set; }

        public bool Pendente
        {
            get
            {
                switch (this.Status)
                {
                    case StatusDeTelefoneDeProprietario.LISTADO:
                    case StatusDeTelefoneDeProprietario.INDICADO:
                    case StatusDeTelefoneDeProprietario.RETORNAR:
                        return true;
                    case StatusDeTelefoneDeProprietario.PROPRIETARIO_CONTATADO:
                    case StatusDeTelefoneDeProprietario.INVALIDO:
                    case StatusDeTelefoneDeProprietario.DESCARTADO:
                        return false;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
    }

    public class LogModelo<T> where T : Enum
    {
        public NomeIndex Operador { get; set; }

        public DateTime Data { get; set; }
        public string Log { get; set; }
        public T Status { get; set; }
    }
}
