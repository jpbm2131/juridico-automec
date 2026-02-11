namespace Pnukee.ERP.Interfaces.BackEnd.Dados
{
    public interface IPostgresConfigsSource : IBDInfoConfigsSource
    {
        public string PostgreeLicenceKey { get; set; }
    }
}
