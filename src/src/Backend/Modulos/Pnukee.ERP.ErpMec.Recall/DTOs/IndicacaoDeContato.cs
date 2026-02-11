using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    public class IndicacaoDeContato : IValidavel
    {
        public string Telefone { get; set; }
        public string Nome { get; set; }


        #region Implementation of IValidavel

        public RetOk Validate()
        {
            if (this.Telefone.IsNullOrEmpty())
            {
                return new RetOk(new ERPException("O campo 'Telefone' é obrigatório"));
            }

            if (!Pnukee.Framework.Net.Cadastal.Contatos.Telefone.Validar(this.Telefone))
            {
                return new RetOk(new ERPException("O campo 'Telefone' deve conter um telefone válido"));
            }

            return new RetOk();
        }

        #endregion
    }

    public class DadosDeAgendamento : IValidavel
    {
        public DateTime DataDeAgendamento { get; set; }
        #region Implementation of IValidavel

        public RetOk Validate()
        {
            if (this.DataDeAgendamento.isNullDate())
            {
                return new RetOk(new ERPException("O campo 'DataDeAgendamento' é requerido"));
            }

            if (this.DataDeAgendamento < DateTime.Today)
            {
                return new RetOk(new ERPException("O campo 'DataDeAgendamento' deve conter uma data maior ou igual a data atual"));
            }

            return new RetOk();
        }

        #endregion
    }
    public class ObservacoesDeContato : IValidavel
    {
        public bool Requerido { get; set; }


        public ObservacoesDeContato()
        {

        }
        public string Descricao { get; set; }

        #region Implementation of IValidavel

        public RetOk Validate()
        {
            if (!Requerido) return new RetOk();
            if (this.Descricao.IsNullOrEmpty())
            {
                return new RetOk(new ERPException("O campo descricao é requerido"));
            }

            return new RetOk();
        }

        #endregion
    }

    public class DadosDeRecallExterno : IValidavel
    {
        public string Concessionaria { get; set; }
        public string Cidade { get; set; }
        public string Descricao { get; set; }

        #region Implementation of IValidavel

        public RetOk Validate()
        {
            if (this.Concessionaria.IsNullOrEmpty())
            {
                return new RetOk(new ERPException("O campo 'Concessionaria' é obrigatório"));
            }

            if (this.Cidade.IsNullOrEmpty())
            {
                return new RetOk(new ERPException("O campo 'Cidade' é obrigatório"));
            }

            return new RetOk();
        }

        #endregion
    }
}
