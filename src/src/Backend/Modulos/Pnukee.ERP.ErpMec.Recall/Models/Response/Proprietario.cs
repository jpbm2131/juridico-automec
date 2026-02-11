using Mapster;
using Pnukee.ERP.Core.Responses;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response;

public class Proprietario
{
    public Proprietario(DTOs.Proprietario Proprietario, OperadorProvider OperadorProvider)
    {
        this.UDoc = new UDocModel(Proprietario.UDoc);
        this.Status = new EnumInfo<DTOs.StatusDeProprietario>((int)Proprietario.Status);

        if (Proprietario.Enderecos.SafeCount() > 0)
        {
            this.Enderecos = Proprietario.Enderecos.Select(x => new Endereco(x)).ToArray();
        } else
        {
            this.Enderecos = Array.Empty<Endereco>();
        }

        this.Contatos = new Contatos(Proprietario.Contatos, OperadorProvider);
        this.Logs = Proprietario.Logs.Select(x => new LogModelo<StatusDeProprietario>(x, OperadorProvider)).ToArray();
        Proprietario.Adapt(this);
    }
    [AdaptIgnore]

    public LogModelo<StatusDeProprietario>[] Logs { get; set; }
    [AdaptIgnore]
    public Contatos Contatos { get; set; }
    [AdaptIgnore]
    public Endereco[] Enderecos { get; set; }

    public int RegistroID { get; set; }
    public string Nome { get; set; }
    [AdaptIgnore]
    public UDocModel UDoc { get; set; }
    public DateTime DataCadastro { get; set; }
    [AdaptIgnore]
    public EnumInfo<DTOs.StatusDeProprietario> Status { get; set; }

}