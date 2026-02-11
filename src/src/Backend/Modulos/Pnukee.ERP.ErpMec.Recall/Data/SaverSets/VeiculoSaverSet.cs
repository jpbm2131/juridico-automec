using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class VeiculoSaverSet : SaverSet<Veiculo>
    {
        public VeiculoSaverSet(Veiculo Veiculo) : base(Veiculo)
        {
        }

        #region Overrides of SaverSet<Veiculo>

        public override SaverPackInfo ObterSaverPackInfo()
        {

            var SP = CriarSaverPackInfo("recall_veiculos", "veiculoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("listaid", o.RefIDs.ListaID, BDDataTypes.INT);
            SP.Campos.Adicionar("chassi", o.Chassi.ToUpperInvariant(), BDDataTypes.STRING, 17);
            SP.Campos.Adicionar("placa", o.Placa?.ToUpperInvariant(), BDDataTypes.STRING, 7);
            SP.Campos.Adicionar("marca", o.Marca, BDDataTypes.STRING, 15);
            SP.Campos.Adicionar("modelo", o.Modelo, BDDataTypes.STRING, 15);
            SP.Campos.Adicionar("status", o.Status, BDDataTypes.INT);
            SP.Campos.Adicionar("proprietario_atualizado", o.ProprietarioAtualizado, BDDataTypes.BOOLEAN);

            return SP;


        }

        #endregion
    }
}
