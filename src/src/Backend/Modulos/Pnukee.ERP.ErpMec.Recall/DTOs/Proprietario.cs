using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net.Cadastal.Docs;

namespace Pnukee.ERP.ErpMec.Recall.DTOs;

public class Proprietario : ObjetoIndexado, ILogSource
{
    private ObjRefIDs _RefIDs;
    private Contatos _ContatoDeRecall;

    public string Nome { get; set; }
    public EnderecoDeProprietario[] Enderecos { get; set; }

    public Contatos Contatos
    {
        get => _ContatoDeRecall ??= new Contatos();
        set => _ContatoDeRecall = value;
    }

    public UDoc UDoc { get; set; }

    public DateTime DataCadastro { get; set; }

    public ObjRefIDs RefIDs => _RefIDs ??= new ObjRefIDs();
    public StatusDeProprietario Status { get; set; }
    public class ObjRefIDs
    {
        public int VeiculoID { get; set; }
    }

    #region Implementation of ILogSource

    public RegistroDeLog[] Logs { get; set; }

    public bool RequerBusca
    {
        get
        {
            switch (this.Status)
            {
                case StatusDeProprietario.LISTADO:
                case StatusDeProprietario.PROCURANDO:
                case StatusDeProprietario.INDICADO:
                case StatusDeProprietario.ATUALIZADO:
                    return true;
                case StatusDeProprietario.DESCARTADO:
                case StatusDeProprietario.CONFIRMADO:
                case StatusDeProprietario.NAO_LOCALIZADO:
                    return false;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    #endregion
}