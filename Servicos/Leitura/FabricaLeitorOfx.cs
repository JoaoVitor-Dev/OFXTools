using OFXTools.Modelos;

namespace OFXTools.Servicos.Leitura
{
    public class FabricaLeitorOfx
    {
        private readonly IReadOnlyList<ILeitorOfx> _leitores;

        public FabricaLeitorOfx(IEnumerable<ILeitorOfx>? leitores = null)
        {
            _leitores = leitores?.ToList() ?? new List<ILeitorOfx>
            {
                new LeitorOfxSicredi(),
                new LeitorOfxSantander()
            };
        }
        public ILeitorOfx ObterLeitor(string conteudo)
        {
            ILeitorOfx? leitor = _leitores.FirstOrDefault(l => l.Reconhece(conteudo));

            if (leitor is null)
                throw new BancoNaoSuportadoException(
                    "Não foi possível identificar o banco do arquivo OFX. " +
                    "Atualmente há suporte para Sicredi e Santander.");

            return leitor;
        }
        public IEnumerable<Banco> BancosSuportados => _leitores.Select(l => l.BancoSuportado);
    }

    public class BancoNaoSuportadoException : Exception
    {
        public BancoNaoSuportadoException(string mensagem) : base(mensagem) { }
    }
}
