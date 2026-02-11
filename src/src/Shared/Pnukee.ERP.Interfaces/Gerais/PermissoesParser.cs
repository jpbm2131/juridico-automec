using System.Text.RegularExpressions;
using Pnukee.ERP.Interfaces.Seguranca;
using Pnukee.Framework.Net;

namespace Pnukee.ERP.Interfaces.Gerais
{
    public class PermissoesParser
    {
        private const int PERMISSAO_FLD_IDX = 0;
        private const int NOME_FLD_IDX = 1;
        private const int DESC_FLD_IDX = 2;
        private const int ENABLED_FLD_IDX = 3;
        private const int GRUPO_FLD_IDX = 4;
        private const int INTERNA_FLD_IDX = 5;


        public string CsvData { get; }

        public PermissoesParser(string CSVData)
        {
            if (string.IsNullOrWhiteSpace(CSVData)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(CSVData));
            CsvData = CSVData;
        }

        public PermissaoInfo[] Parse()
        {
            var RegexPattern = @"\r\n?|\n";
            var Lines = Regex.Replace(CsvData, RegexPattern, @"\n").Split(@"\n");

            var Permissoes = new Dictionary<string, PermissaoInfo>();

            foreach (var Line in Lines)
            {

                var Campos = ObterCampos(Line);
                var RetValidacao = ValidarCampos(Campos);
                if (!RetValidacao)
                {
                    throw RetValidacao.Exception;
                }

                if (Permissoes.ContainsKey(Campos[PERMISSAO_FLD_IDX].ToLowerInvariant()))
                {
                    throw new InvalidOperationException($"Existe permissão duplicada na definição do módulo. Permissão: '{Campos[PERMISSAO_FLD_IDX]}'");
                }

                Permissoes.Add(Campos[0].ToLowerInvariant(), new PermissaoInfo(
                    Campos[GRUPO_FLD_IDX],
                    BoolParse(Campos[ENABLED_FLD_IDX]),
                    Campos[PERMISSAO_FLD_IDX],
                    Campos[NOME_FLD_IDX],
                    Campos[DESC_FLD_IDX],
                    BoolParse(Campos[INTERNA_FLD_IDX]))
                    );
            }

            return Permissoes.Select(x => x.Value).ToArray();

        }

        private bool BoolParse(string Campo)
        {
            return Campo switch
            {
                "1" => true,
                "0" => false,
                _ => bool.Parse(Campo)
            };
        }

        private RetOk ValidarCampos(string[] Campos)
        {

            if (Campos.Length < 6)
            {
                return new RetOk(new InvalidOperationException($"As definições de permissões em formato CSV não são válidas são necessários 6 campos (Permissão, Nome, Descrição, ativo, grupo, Interna))"));
            }

            if (Campos[PERMISSAO_FLD_IDX].IsNullOrEmpty())
            {
                return new RetOk(new InvalidOperationException($"O campo permissão do csv [idx: {PERMISSAO_FLD_IDX} / campo {PERMISSAO_FLD_IDX + 1}] deve conter um valor."));
            }

            if (Campos[NOME_FLD_IDX].IsNullOrEmpty())
            {
                return new RetOk(new InvalidOperationException($"O campo nome da permissão do csv [idx: {NOME_FLD_IDX} / campo {NOME_FLD_IDX + 1}] deve conter um valor."));
            }

            if (Campos[DESC_FLD_IDX].IsNullOrEmpty())
            {
                return new RetOk(new InvalidOperationException($"O campo descrição da permissão do csv [idx: {DESC_FLD_IDX} / campo {DESC_FLD_IDX + 1}] deve conter um valor."));
            }


            if (!bool.TryParse(Campos[ENABLED_FLD_IDX], out _) && !(Campos[ENABLED_FLD_IDX].Equals("0") || Campos[ENABLED_FLD_IDX].Equals("1")))
            {
                return new RetOk(new InvalidOperationException($"O campo Ativo do csv [idx: {ENABLED_FLD_IDX} / campo {ENABLED_FLD_IDX + 1}] deve conter um valor conversível para booleano"));
            }

            if (!bool.TryParse(Campos[INTERNA_FLD_IDX], out _) && !(Campos[INTERNA_FLD_IDX].Equals("0") || Campos[INTERNA_FLD_IDX].Equals("1")))
            {
                return new RetOk(new InvalidOperationException($"O campo Ativo do csv [idx: {INTERNA_FLD_IDX} / campo {INTERNA_FLD_IDX + 1}] deve conter um valor conversível para booleano"));
            }

            return new RetOk();

        }

        private string[] ObterCampos(string Line)
        {
            return Line.Split(",");

        }
    }
}
