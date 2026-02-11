using System.Text;
using Konscious.Security.Cryptography;
using Pnukee.ERP.Interfaces.BackEnd.Auth;
using Pnukee.Framework.Net.Utils;

namespace Pnukee.ERP.Modulos.Identidades.PasswordHelper
{
    internal class ArgonBuilder
    {
        private const int DEFAULT_PARALELISMO = 2;
        private const int DEFAULT_MEM_FACTOR = 64;
        private const int DEFAULT_INTERACOES = 20;
        private const int DEFAULT_HASH_SIZE = 16;
        private const ArgonEngines DEFAULT_ARGON_ENGINE = ArgonEngines.ARGON_2ID;

        public ArgonBuilder(string RawHash)
        {
            this.Invalido = true;
            if (RawHash.Length < 128)
            {
                this.Invalido = true;
                return;
            }

            this.ParseHash(RawHash);
            this.Invalido = false;

        }

        public ArgonBuilder(byte[] Hash, byte[] Salt, byte[] Segredo, ArgonEngines Engine, int MemFactor, int Interacoes, int Paralelismo)
        {

            this.Hash = ConvertBytes(Hash);
            this.Salt = ConvertBytes(Salt);
            this.Segredo = ConvertBytes(Segredo);
            this.Engine = Engine;
            this.MemFactor = MemFactor;
            this.Interacoes = Interacoes;
            this.Paralelismo = Paralelismo;

            this.Invalido = !this.Validate();

        }

        public ArgonBuilder(string Hash, string Salt, string Segredo, ArgonEngines Engine, int MemFactor, int Interacoes, int Paralelismo)
        {

            this.Hash = Hash;
            this.Salt = Salt;
            this.Segredo = Segredo;
            this.Engine = Engine;
            this.MemFactor = MemFactor;
            this.Interacoes = Interacoes;
            this.Paralelismo = Paralelismo;

            this.Invalido = !this.Validate();
        }

        private static string ConvertBytes(byte[] Bytes)
        {
            return BitConverter.ToString(Bytes).ToUpperInvariant().Replace("-", "");
        }

        private void ParseHash(string RawHash)
        {
            var ByteStr = RawHash.Substring(0, 2);

            using var MemStream = new MemoryStream(Enumerable.Range(0, RawHash.Length)
                .Where(x => x % 2 == 0)
                .Select(x => Convert.ToByte(RawHash.Substring(x, 2), 16))
                .ToArray());

            using var BinReader = new BinaryReader(MemStream);
            MemStream.Position = MemStream.Length - 1;
            var HeaderSz = BinReader.ReadByte();

            MemStream.Position = MemStream.Length - (HeaderSz / 2) - 1;
            var ParalelismoVal = BinReader.ReadByte();
            var MenFactorVal = BinReader.ReadInt16();
            var InteracoesVal = BinReader.ReadInt16();
            var EngineVal = BinReader.ReadByte();
            var SaltSzVal = BinReader.ReadByte();
            var SecretSzVal = BinReader.ReadByte();
            var HashSzVal = BinReader.ReadByte();

            MemStream.Position = 0;

            var SaltBytes = new byte[SaltSzVal / 2];

            // ReSharper disable MustUseReturnValue
            BinReader.Read(SaltBytes, 0, SaltBytes.Length);
            var SecretBytes = new byte[SecretSzVal / 2];
            BinReader.Read(SecretBytes, 0, SecretBytes.Length);
            var HashBytes = new byte[HashSzVal / 2];
            BinReader.Read(HashBytes, 0, HashBytes.Length);
            // ReSharper restore MustUseReturnValue

            this.Salt = ConvertBytes(SaltBytes);
            this.Segredo = ConvertBytes(SecretBytes);
            this.Hash = ConvertBytes(HashBytes);


            this.Paralelismo = ParalelismoVal;
            this.MemFactor = MenFactorVal;
            this.Interacoes = InteracoesVal;
            this.Engine = (ArgonEngines)EngineVal;

        }

        public bool Invalido { get; }
        public string Hash { get; private set; }
        public string Salt { get; private set; }
        public string Segredo { get; private set; }
        public ArgonEngines Engine { get; private set; }
        public int MemFactor { get; private set; }
        public int Interacoes { get; private set; }
        public int Paralelismo { get; private set; }

        /// <summary>
        /// Obtem protocolo de hash de 64 bytes com as instruções de regeneração
        /// </summary>
        public string FormatarHash()
        {
            if (!this.Validate())
            {
                throw new InvalidOperationException("A instância não está pronta para formatar o Hash");
            }

            //byte[] Hash, byte[] Segredo, byte[] Salt, int Paralelismo, int MemFactor, int Interacoes, ArgonEngines ArgonEngine

            var SB = new StringBuilder();

            //16 Bytes de Salt (32 Chars)
            SB.Append(this.Salt);

            //16 Bytes de Secret (32 Chars)
            SB.Append(this.Segredo);

            //16 bytes de Hash (32 Chars)
            SB.Append(this.Hash);

            var sParalelismo = Convert.ToString(this.Paralelismo, 16).PadLeft(2, '0');
            var sMemFactor = Convert.ToString(this.MemFactor, 16).PadRight(4, '0');
            var sInteracoes = Convert.ToString(this.Interacoes, 16).PadRight(4, '0');
            var sArgonEngine = Convert.ToString((int)this.Engine, 16).PadLeft(2, '0');
            var SaltLen = Convert.ToString(this.Salt.Length, 16).PadLeft(2, '0');
            var SecretLen = Convert.ToString(this.Segredo.Length, 16).PadLeft(2, '0');
            var HashLen = Convert.ToString(this.Hash.Length, 16).PadLeft(2, '0');

            var HeaderSz = SaltLen.Length + SecretLen.Length + HashLen.Length + sArgonEngine.Length + sInteracoes.Length + sMemFactor.Length + sParalelismo.Length;
            var sHeaderLen = Convert.ToString(HeaderSz, 16).PadLeft(2, '0');


            var TotalSz = this.Salt.Length + this.Segredo.Length + this.Hash.Length + HeaderSz + sHeaderLen.Length;

            var FillBytes = (128 - TotalSz) / 2;

            var Fill = BitConverter.ToString(Encoding.UTF8.GetBytes(Randomizes.StringRandomica(FillBytes))).Replace("-", "");


            SB.Append(Fill);
            SB.Append(sParalelismo);
            SB.Append(sMemFactor);
            SB.Append(sInteracoes);
            SB.Append(sArgonEngine);
            SB.Append(SaltLen);
            SB.Append(SecretLen);
            SB.Append(HashLen);
            SB.Append(sHeaderLen);

            return SB.ToString();

        }

        private bool Validate()
        {

            if (this.Salt.IsNullOrEmpty() || this.Segredo.IsNullOrEmpty() || this.Hash.IsNullOrEmpty())
            {
                return false;
            }

            if (this.MemFactor == 0 || this.Interacoes == 0 || this.Paralelismo == 0)
            {
                return false;
            }

            return true;
        }

        public static ArgonBuilder CalcularHash(ICredenciais Credenciais)
        {
            return CalcularHash(Credenciais, DEFAULT_ARGON_ENGINE, DEFAULT_INTERACOES, DEFAULT_PARALELISMO, DEFAULT_MEM_FACTOR, DEFAULT_HASH_SIZE);
        }


        private static ArgonBuilder CalcularHash(ICredenciais Credenciais, ArgonEngines ArgonEngine, int Interacoes, int Paralelismo, int MemFactor, int HashSize)
        {
            var Username = Credenciais.Username.ToLowerInvariant();
            var Senha = Credenciais.Senha;


            var Segredo = Crypto.MD5HashBytes(new string(Username.ToLowerInvariant().Reverse().ToArray()));
            var Salt = Crypto.MD5HashBytes(Username.ToUpperInvariant());

            //https://github.com/kmaragon/Konscious.Security.Cryptography;
            using var Argon = ObterArgonEngine(ArgonEngine, Encoding.UTF8.GetBytes(Senha));

            Argon.DegreeOfParallelism = Paralelismo;
            Argon.MemorySize = MemFactor * 1024;
            Argon.Iterations = Interacoes;
            Argon.Salt = Salt;
            Argon.KnownSecret = Segredo;

            var Hash = Argon.GetBytes(HashSize);

            return new ArgonBuilder(Hash, Salt, Segredo, ArgonEngine, MemFactor, Interacoes, Paralelismo);
        }

        private static Argon2 ObterArgonEngine(ArgonEngines ArgonEngine, byte[] Senha)
        {
            return ArgonEngine switch
            {
                ArgonEngines.ARGON_2D => new Argon2d(Senha),
                ArgonEngines.ARGON_2I => new Argon2i(Senha),
                ArgonEngines.ARGON_2ID => new Argon2id(Senha),
                _ => throw new ArgumentOutOfRangeException(nameof(ArgonEngine), ArgonEngine, null)
            };
        }


        public ValidacaoResults ValidarCredenciais(ICredenciais Credenciais)
        {

            var ArgonRef = ArgonBuilder.CalcularHash(Credenciais);

            if (ArgonRef.Hash.Equals(this.Hash))
            {
                return ValidacaoResults.VALIDO;
            }

            if (
                this.Interacoes != ArgonRef.Interacoes ||
                this.Engine != ArgonRef.Engine ||
                this.Paralelismo != ArgonRef.Paralelismo ||
                this.MemFactor != ArgonRef.MemFactor)
            {

                ArgonRef = ArgonRef.RecalcularHash(Credenciais, this.Engine, this.Interacoes, this.Paralelismo, this.MemFactor, DEFAULT_HASH_SIZE);
                if (ArgonRef.Hash.Equals(this.Hash))
                {
                    return ValidacaoResults.VALIDO_DESATUALIZADO;

                }
            }

            return ValidacaoResults.INVALIDO;

        }

        private ArgonBuilder RecalcularHash(ICredenciais Credenciais, ArgonEngines ArgonEngine, int Interacoes, int Paralelismo, int MemFactor, int HashSize)
        {
            return CalcularHash(Credenciais, ArgonEngine, Interacoes, Paralelismo, MemFactor, HashSize);
        }
    }
}