using Mapster;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.ErpMec.Recall.Models.Response
{
    public class VeiculoDeGrupo
    {
        public VeiculoDeGrupo(DTOs.Veiculo Veiculo)
        {
            Veiculo.Adapt(this);
            DefinirCidadeEUF(Veiculo);

        }

        private void DefinirCidadeEUF(DTOs.Veiculo Veiculo)
        {

            var Prop = Veiculo.Proprietarios.Last();
            if (Prop is null)
            {
                Cidade = "N/D";
                UF = string.Empty;
            } else
            {
                if (Prop.Enderecos.SafeCount() > 0)
                {
                    var Endereco = Prop.Enderecos?.Last();
                    if (Endereco is null)
                    {
                        Cidade = "N/D";
                        UF = string.Empty;
                    } else
                    {
                        Cidade = Endereco.Cidade;
                        UF = Endereco.UF;
                    }
                }

            }

        }

        public int RegistroID { get; set; }
        public string Chassi { get; set; }
        public string Modelo { get; set; }
        public string Cidade { get; set; }
        public string UF { get; set; }
    }
}