using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.Interfaces.Gerais;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Locais;

namespace Pnukee.ERP.ErpMec.Recall.DTOs
{
    public class Veiculo : ObjetoIndexado, IIDentificadorDeVeiculo, ILogSource
    {
        private VeiculoRefIDs _RefIDs;

        public const string CIDADE_NAO_DISPONIVEL_STR = "Não Disponível";

        public string Chassi { get; set; }
        public string Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public Proprietario[] Proprietarios { get; set; }

        public VeiculoRefIDs RefIDs => _RefIDs ??= new VeiculoRefIDs();
        public StatusDeVeiculo Status { get; set; }

        public class VeiculoRefIDs
        {
            public int ListaID { get; set; }
            public int RecallID { get; set; }
        }

        public UF UF
        {
            get
            {
                if (this.Proprietarios.SafeCount() == 0) return null;
                if (Proprietarios.Last().Enderecos.SafeCount() == 0) return null;

                var PropUF = this.Proprietarios.Last()?.Enderecos.Last().UF;

                if (PropUF is null) return null;

                try
                {
                    return UFs.ObterUF(PropUF);
                } catch (Exception)
                {
                    return null;
                }

            }
        }

        public bool ProprietarioAtualizado { get; set; }

        #region Implementation of ILogSource

        public RegistroDeLog[] Logs { get; set; }

        #endregion

        public string ObterCidade()
        {
            if (this.Proprietarios.SafeCount() == 0) return CIDADE_NAO_DISPONIVEL_STR;

            var LastProp = this.Proprietarios.Last();

            if (LastProp.Enderecos.SafeCount() == 0) return CIDADE_NAO_DISPONIVEL_STR;

            var GrupoCidades = LastProp.Enderecos
                .GroupBy(x => x.Cidade)
                .Select(x => new { Cidade = x.Key, Total = x.Count() })
                .OrderByDescending(x => x.Total).ToArray();


            return GrupoCidades[0].Cidade.PCase();


        }
    }
}
