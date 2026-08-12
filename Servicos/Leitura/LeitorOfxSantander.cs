using OFXTools.Modelos;

namespace OFXTools.Servicos.Leitura
{
    public class LeitorOfxSantander : LeitorOfxBase
    {
        public override Banco BancoSuportado => Banco.Santander;

        // Código do Santander no sistema bancário (tag BANKID).
        protected override string[] CodigosBanco => new[] { "033" };

        protected override string[] PalavrasChaveIdentificacao => new[]
        {
            "SANTANDER"
        };
    }
}
