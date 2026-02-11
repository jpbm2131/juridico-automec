using Pnukee.Framework.Net;

namespace Pnukee.ERP.Interfaces.BackEnd.UI;

public interface IMenuItem : IObjetoIndexado
{

    public string Caption { get; set; }
    public bool Visivel { get; set; }
    public IMenuItem Parent { get; set; }
    public IMenuItem[] Childs { get; set; }
    public string IconClass { get; set; }
    public string Link { get; set; }

    public bool Root { get; }
    public bool InicioDeGrupo { get; set; }
    public string[] Permissoes { get; set; }
    public int Ordem { get; set; }
}