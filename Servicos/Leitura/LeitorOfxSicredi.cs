using OFXTools.Modelos;

namespace OFXTools.Servicos.Leitura
{
    public class LeitorOfxSicredi : LeitorOfxBase
    {
        public override Banco BancoSuportado => Banco.Sicredi;

        // Código do Sicredi no sistema bancário (tag BANKID).
        protected override string[] CodigosBanco => new[] { "748" };

        protected override string[] PalavrasChaveIdentificacao => new[]
        {
            "SICREDI"
        };
    }
}
