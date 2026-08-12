using System.IO;
using OFXTools.Infraestrutura;

namespace OFXTools.Modelos
{
    public class DocumentoOfx : ObjetoObservavel
    {
        private string _agencia = string.Empty;
        private string _conta = string.Empty;
        public string CaminhoArquivo { get; set; } = string.Empty;
        public string NomeArquivo => Path.GetFileName(CaminhoArquivo);
        public Banco Banco { get; set; } = Banco.Desconhecido;
        public string CodigoBanco { get; set; } = string.Empty;
        public string Agencia
        {
            get => _agencia;
            set => DefinirValor(ref _agencia, value);
        }
        public string Conta
        {
            get => _conta;
            set => DefinirValor(ref _conta, value);
        }
        public string TipoConta { get; set; } = string.Empty;
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public List<MovimentacaoOfx> Movimentacoes { get; } = new();
        public string ConteudoOriginal { get; set; } = string.Empty;
        public string Cabecalho { get; set; } = string.Empty;
        public string PeriodoFormatado
        {
            get
            {
                if (DataInicio is null && DataFim is null)
                    return "—";

                string inicio = DataInicio?.ToString("dd/MM/yyyy") ?? "?";
                string fim = DataFim?.ToString("dd/MM/yyyy") ?? "?";
                return $"{inicio} a {fim}";
            }
        }
        public string SugerirNomePorPeriodo()
        {
            if (DataInicio is null && DataFim is null)
                return Path.GetFileNameWithoutExtension(NomeArquivo);

            DateTime inicio = DataInicio ?? DataFim!.Value;
            DateTime fim = DataFim ?? DataInicio!.Value;

            string extensao = Path.GetExtension(NomeArquivo);
            if (string.IsNullOrEmpty(extensao))
                extensao = ".ofx";

            string prefixoBanco = Banco switch
            {
                Banco.Sicredi => "sicredi_",
                Banco.Santander => "santander_",
                _ => string.Empty
            };

            string baseNome = $"{prefixoBanco}{inicio:dd_MM_yyyy}_ate_{fim:dd_MM_yyyy}";
            return baseNome + extensao;
        }
    }
}
