using Pnukee.ERP.Core.BackEnd.Common;
using Pnukee.ERP.Core.Contatantes;
using Pnukee.ERP.Core.Logs;
using Pnukee.ERP.ErpMec.Recall.Code;
using Pnukee.ERP.Interfaces.Exceptions;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Contatos;
using Pnukee.Framework.Net.Cadastal.Docs;
using Pnukee.Framework.Net.Cadastal.Locais;
using Pnukee.Framework.Net.Data.DataPacks;
using Serilog;

namespace Pnukee.ERP.ErpMec.Recall.ProcessadorDeLista
{
    internal class ListaItemFiller : DataFiller<ListaItem>
    {

        private readonly EscalaDeCEP _EscalaDeCEP = new();

        public ILogger Log { get; }

        readonly string[] _Marcas = { "Chevrolet", "GM" };

        public ListaItemFiller(DataPackSource DataPackSource, ILogger Log) : base(DataPackSource)
        {
            this.Log = Log;
        }

        public ListaItemFiller(DataPackSource DataPackSource, ListaItem Instancia, ILogger Log) : base(DataPackSource, Instancia)
        {
            this.Log = Log;
        }

        #region Overrides of DataFiller<Veiculo>

        protected override void Popular(ListaItem o, DataPack Dados)
        {
            var RetVal = ValidarCampos(Dados);
            if (!RetVal)
            {
                Log.ToError(RetVal.Exception, $"Há Campo(s) ausente(s) na lista");
                throw RetVal.Exception;
            }

            try
            {
                o.Veiculo = PopularVeiculo(Dados);
                o.Proprietario = PopularProprietario(Dados);
            } catch (Exception e)
            {
                Log.ToError(e, $"Erro Efetuando Filler de dados de veiculo da lista de recall");
                throw;
            }


        }

        private RetOk ValidarCampos(DataPack Dados)
        {
            var Campos = "documento,chassis,placa,marca/modelo,uf,nome,ddd 1,telefone 1".Split(',');

            foreach (var campo in Campos)
            {
                if (!Dados.ConfirmarExistenciaDoCampo(campo)) return GerarExceptionDeCampo(campo);
            }

            return new RetOk();
        }

        private RetOk GerarExceptionDeCampo(string Campo)
        {
            return new RetOk(new UIERPException($"A lista não contém o campo '{Campo}'.", $"A lista não contém o campo '{Campo}'.", ErrorCodes.CAMPO_LISTA_AUSENTE, true));
        }

        #endregion

        #region Veiculo

        private VeiculoListaItem PopularVeiculo(DataPack Dados)
        {
            var MarcaModelo = Dados.ObterDataString("Marca/Modelo");
            var Marca = ExtrairMarca(MarcaModelo);
            var Modelo = ExtrairModelo(Marca, MarcaModelo);

            return new VeiculoListaItem()
            {
                Placa = Dados.ObterDataString("placa"),
                Chassi = Dados.ObterDataString("chassis"),
                Marca = Marca,
                Modelo = Modelo
            };
        }
        private string ExtrairMarca(string MarcaModelo)
        {

            if (MarcaModelo.Contains($"/"))
            {
                var Val = MarcaModelo.Split("/");
                foreach (var Campo in Val)
                {
                    if (Campo.IsNullOrEmpty()) continue;
                    var Marca = _Marcas.FirstOrDefault(x => Campo.Equals(x, StringComparison.OrdinalIgnoreCase));
                    if (Marca.IsNullOrEmpty())
                    {
                        return "N/D";
                    }

                    return Marca;
                }
            }

            return "N/D";


        }


        private string ExtrairModelo(string Marca, string MarcaModelo)
        {

            if (Marca.Equals("N/D")) return MarcaModelo;
            MarcaModelo = MarcaModelo.Replace(Marca, "", StringComparison.OrdinalIgnoreCase);
            if (MarcaModelo.StartsWith("/"))
            {
                MarcaModelo = MarcaModelo.Substring(1);
            }

            return MarcaModelo;

        }

        #endregion

        #region Proprietário

        private ProprietarioListaItem PopularProprietario(DataPack Dados)
        {

            return new ProprietarioListaItem()
            {
                Nome = Dados.ObterDataString("nome").PCase(),
                UDoc = UDoc.TryParse(Dados.ObterDataString("Documento")),
                Endereco = ObterEndereco(Dados),
                Contatos = ObterContatos(Dados)
            };

        }

        #region Endereço

        private EnderecoListItem ObterEndereco(DataPack Dados)
        {

            var Ret = new EnderecoListItem()
            {
                Bairro = Dados.ObterDataString("bairro"),
                Endereco = Dados.ObterDataString("endereço"),
                CEP = Dados.ObterDataString("cep"),
                Cidade = Dados.ObterDataString("cidade")?.PCase()
            };

            if (Dados.ConfirmarExistenciaDoCampo("uf"))
            {
                var HasUF = UFs.TryParse(Dados.ObterDataString("uf"), out var UFItem);
                if (HasUF)
                {
                    Ret.UF = Dados.ObterDataString("uf");
                }

            }

            if (!Ret.CEP.IsNullOrEmpty() && !Ret.CEP.SomenteNumeros().IsNullOrEmpty())
            {
                Ret.UF = EnsureUF(Dados.ObterDataString("uf"), Dados.ObterDataString("cep"));
            } else
            {
                if (Ret.Cidade.IsNullOrEmpty())
                {
                    Ret.Invalidar();
                }
            }

            return !Ret.Valido ? null : Ret;
        }
        private string EnsureUF(string UF, string CEP)
        {
            if (UF.IsNullOrEmpty())
            {
                return _EscalaDeCEP.ObterUFPelaFaixa(CEP).Sigla;
            }


            if (_EscalaDeCEP.ConfirmarEscala(UF, CEP))
            {
                return UF;
            }

            return _EscalaDeCEP.ObterUFPelaFaixa(CEP).Sigla;

        }

        #endregion

        #region Contatos

        private ContatosListItem ObterContatos(DataPack Dados)
        {
            var Ret = new ContatosListItem();

            var Tels = new List<Telefone>
            {
                ObterFone(Dados, 1),
                ObterFone(Dados, 2),
                ObterFone(Dados, 3),
            };

            var Emails = new List<Email>
            {
                ObterEmail(Dados, 1),
                ObterEmail(Dados, 2),
                ObterEmail(Dados, 3),
            };


            Ret.Telefones = Tels.Where(X => X is not null).Select(x => x.Raw).ToArray();
            Ret.Emails = Emails.Where(X => X is not null).Select(x => x.Endereco).ToArray();

            return Ret;

        }

        private Email ObterEmail(DataPack Dados, int Index)
        {
            try
            {
                if (Index > 1)
                {
                    if (Dados.ConfirmarExistenciaDoCampo("Email " + Index))
                    {
                        return Email.TryParse(Dados.ObterDataString("Email " + Index, string.Empty));
                    }

                    return null;
                }

                return Email.TryParse(Dados.ObterDataString("Email " + Index, string.Empty));

            } catch (Exception e)
            {
                return null;
            }


        }

        private Telefone ObterFone(DataPack Dados, int Index)
        {

            var DDD = Dados.ObterDataString("ddd " + Index, "00");
            var Tel = Dados.ObterDataString("telefone " + Index, "0");


            var FNumeros = DDD + Tel;
            FNumeros = FNumeros.SomenteNumeros();
            if (FNumeros.Length < 10) return null;

            return Telefone.TryParse(FNumeros);

        }

        #endregion

        #endregion


    }
}
