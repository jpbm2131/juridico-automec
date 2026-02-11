namespace Pnukee.ERP.Notificacoes;

public sealed class NTFDestino
{
    private NTFDestino(NTFDestinosTipos Tipo)
    {
        this.Tipo = Tipo;
    }

    public NTFDestinosTipos Tipo { get; }

    public int OperadorID { get; init; }
    public int ClienteID { get; init; }


    public static NTFDestino Operador(int OperadorID, int ClienteID)
    {
        return new NTFDestino(NTFDestinosTipos.OPERADOR)
        {
            OperadorID = OperadorID,
            ClienteID = ClienteID
        };
    }
    public static NTFDestino[] Operadores(int[] OperadorIDs, int ClienteID)
    {
        return OperadorIDs.Select(x => NTFDestino.Operador(x, ClienteID)).ToArray();
    }

    public static NTFDestino[] Operadores((int OperadorID, int ClienteID)[] Operadores)
    {
        return Operadores.Select(x => NTFDestino.Operador(x.OperadorID, x.ClienteID)).ToArray();
    }
    public static NTFDestino Cliente(int ClienteID)
    {
        return new NTFDestino(NTFDestinosTipos.CLIENTE)
        {
            ClienteID = ClienteID
        };
    }
    public static NTFDestino[] Clientes(int[] ClienteIDs)
    {
        return ClienteIDs.Select(NTFDestino.Cliente).ToArray();
    }
    public static NTFDestino ClienteAdmins(int ClienteID)
    {
        return new NTFDestino(NTFDestinosTipos.ADMINS)
        {
            ClienteID = ClienteID
        };
    }
    public static NTFDestino[] ClientesAdmins(int[] ClienteIDs)
    {
        return ClienteIDs.Select(NTFDestino.ClienteAdmins).ToArray();
    }
    public static NTFDestino ClienteGrupo(string Grupo, int ClienteID)
    {
        return new NTFDestino(NTFDestinosTipos.GRUPO)
        {
            ClienteID = ClienteID
        };
    }
    public static NTFDestino[] ClientesGrupo(string Grupo, int[] ClienteIDs)
    {
        return ClienteIDs.Select(x => NTFDestino.ClienteGrupo(Grupo, x)).ToArray();
    }
    public static NTFDestino[] ClientesGrupos((string Grupo, int ClienteID)[] Grupos)
    {
        return Grupos.Select(x => NTFDestino.ClienteGrupo(x.Grupo, x.ClienteID)).ToArray();
    }
    public static NTFDestino Global()
    {
        return new NTFDestino(NTFDestinosTipos.GLOBAL);
    }
    public static NTFDestino Gerencial()
    {
        return new NTFDestino(NTFDestinosTipos.GERENCIAL);
    }


}