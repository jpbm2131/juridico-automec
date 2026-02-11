using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class ProprietarioSaverSet : SaverSet<Proprietario>
    {
        public ProprietarioSaverSet(Proprietario Proprietario) : base(Proprietario)
        {
        }

        #region Overrides of SaverSet<Proprietario>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("recall_veiculos_proprietarios", "proprietarioid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("nome", o.Nome.PCase(), BDDataTypes.STRING, 50);
            SP.Campos.Adicionar("veiculoid", o.RefIDs.VeiculoID, BDDataTypes.INT);
            SP.Campos.Adicionar("udoc", o.UDoc?.ToString(false), BDDataTypes.STRING, 14);
            SP.Campos.Adicionar("status", o.Status, BDDataTypes.TINYINT, 14);


            if (o.RegistroID == 0)
            {
                if (o.DataCadastro.isNullDate())
                {
                    o.DataCadastro = DateTime.Now;
                }

                SP.Campos.Adicionar("datacadastro", o.DataCadastro, BDDataTypes.DATAHORA);

            }

            return SP;



        }

        #endregion
    }
}
