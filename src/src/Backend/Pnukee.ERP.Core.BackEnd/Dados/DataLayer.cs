using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.Interfaces.Kernel;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD;
using Pnukee.Framework.Net.Data.BD.PostgreSQL;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;
using Pnukee.Framework.Net.Data.DataSavers;
using Serilog;

namespace Pnukee.ERP.Core.BackEnd.Dados
{
    public abstract class DataLayer : IBDConectorProvider
    {
        public DataLayer(IConectores Conectores, ILogger Logger)
        {
            this.Conectores = (Conectores)Conectores;
            this.Log = Logger;
        }

        protected ILogger Log { get; }
        protected Conectores Conectores { get; }
        protected BDConector BDConector => ((Conectores)this.Conectores).BDConector;

        protected SQLSelectBuilder SQLBuilder => new SQLSelectBuilder(new PostgreSQLSQLSelectBuilderDirector());

        protected RetornoDeOperacao<T> Salvar<T>(SaverSet<T> SaverSet) where T : class, IObjetoIndexado
        {

            var SaverDirector = new PgSaverDirector(this.BDConector);
            var Saver = new Saver(SaverDirector);

            var Ret = Saver.Salvar<T>(SaverSet);
            if (!Ret)
            {
                this.Log.AddVar("Objeto", SaverSet.OrigemDeDados).ToError(Ret.Exception, $"Ocorreu um erro salvando um objeto.");
            }

            return Ret;
        }

        protected RetornoDeOperacao<T[]> SalvarLista<T>(T[] Lista, Func<T, SaverSet<T>> ItemSaverSet) where T : class, IObjetoIndexado
        {

            var SaverDirector = new PgSaverDirector(this.BDConector);
            var Saver = new Saver(SaverDirector);

            return Saver.SalvarLista<T>(Lista, ItemSaverSet);

        }

        public BDConexaoControle IniciarConexao()
        {
            var Ret = this.BDConector.Conectar();
            if (Ret.ControladorPrimario)
            {
                this.Log.Verbose($"Iniciando conexao em lote");
                Ret.OnDispose(() => { this.Log.Verbose("Finalizada conexão de lote"); });
            }

            return Ret;
        }


        public void FinalizarConexao(BDConexaoControle BDControle)
        {
            this.BDConector.Desconectar(BDControle);
        }

        public BDTransacaoControle Transacionar()
        {
            return BDConector.IniciarTransacao();

        }

        #region Implementation of IBDConectorProvider

        public BDConector ObterBDConector()
        {

            return BDConector;
        }

        #endregion
    }
}
