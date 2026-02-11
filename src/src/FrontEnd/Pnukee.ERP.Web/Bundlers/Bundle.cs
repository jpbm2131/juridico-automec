using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.ERP.Interfaces.Gerais;

namespace Pnukee.ERP.Web.Bundlers;

public class Bundle : Objeto
{
    internal Bundle(JToken JBundle)
    {
        this.Source = "WebRoot";
        this.AssemblyName = this.GetType().Assembly.FullName;
        JsonConvert.PopulateObject(JBundle.ToString(), this);

        this.Dev = this.InputFiles.Any(x => x.StartsWith("#"));

    }

    public string Nome { get; set; }
    public bool Virtual { get; set; }
    public string Source { get; set; }
    public string OutputFileName { get; set; }
    public string[] InputFiles { get; set; }
    public string AssemblyName { get; set; }
    public bool Dev { get; set; }

    #region Overrides of Objeto

    protected override string GetToString()
    {
        return this.Nome;
    }

    #endregion
}