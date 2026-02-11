using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net.Data.DataPacks;

namespace Pnukee.ERP.ErpMec.Recall.Data.Fillers
{
    internal class VeiculoFiller : DataFiller<Veiculo>
    {
        public VeiculoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public VeiculoFiller(DataPackSource DataPackSource, Veiculo Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Veiculo>

        protected override void Popular(Veiculo o, DataPack Dados)
        {
            o.Placa = Dados.ObterDataString("placa");
            o.Chassi = Dados.ObterDataString("chassi");
            o.Marca = Dados.ObterDataString("marca");
            o.Modelo = Dados.ObterDataString("modelo");
            o.Status = (StatusDeVeiculo)Dados.ObterDataInt("status");
            o.RegistroID = Dados.ObterDataInt("veiculoid");
            o.ProprietarioAtualizado = Dados.ObterDataBol("proprietario_atualizado");

            o.RefIDs.ListaID = Dados.ObterDataInt("listaid");
            o.RefIDs.RecallID = Dados.ObterDataInt("recallid");

        }

        #endregion
    }
}
