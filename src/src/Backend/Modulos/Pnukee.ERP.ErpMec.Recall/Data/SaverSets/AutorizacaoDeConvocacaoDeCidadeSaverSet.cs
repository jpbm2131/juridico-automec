using Pnukee.ERP.ErpMec.Recall.DTOs;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace Pnukee.ERP.ErpMec.Recall.Data.SaverSets
{
    internal class AutorizacaoDeConvocacaoDeCidadeSaverSet : SaverSet<AutorizacaoDeConvocacaoDeCidade>
    {
        public AutorizacaoDeConvocacaoDeCidadeSaverSet(AutorizacaoDeConvocacaoDeCidade OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<AutorizacaoDeConvocacaoDeCidade>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("recall_listas_cidades_autorizacoes", "registroid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("listaid", o.RefIDs.ListaID, BDDataTypes.INT);
            SP.Campos.Adicionar("cidade", o.Cidade.PCase(), BDDataTypes.STRING, 100);
            SP.Campos.Adicionar("uf", o.UF.Sigla, BDDataTypes.STRING, 2);
            SP.Campos.Adicionar("operadorid", o.RefIDs.OperadorID, BDDataTypes.STRING);

            if (SP.NovoRegistro)
            {
                if (o.Data.isNullDate()) o.Data = DateTime.Now;
                SP.Campos.Adicionar("data", o.Data, BDDataTypes.DATAHORA);
            }

            return SP;

        }

        #endregion
    }
}
