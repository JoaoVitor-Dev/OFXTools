using System.IO;
using OFXTools.Infraestrutura;
using OFXTools.Modelos;
using OFXTools.Servicos;

namespace OFXTools.ViewModels
{
    public class JanelaPrincipalViewModel : ObjetoObservavel
    {
        private readonly IServicoOfx _servicoOfx;
        private readonly ISeletorArquivo _seletorArquivo;

        private DocumentoOfx? _documento;
        private string _nomeArquivoEditavel = string.Empty;
        private string _mensagemStatus = "Selecione um arquivo OFX para começar.";
        private bool _ocupado;

        public JanelaPrincipalViewModel(IServicoOfx servicoOfx, ISeletorArquivo seletorArquivo)
        {
            _servicoOfx = servicoOfx;
            _seletorArquivo = seletorArquivo;

            ComandoAbrir = new ComandoRelay(Abrir, () => !Ocupado);
            ComandoSalvarAlteracoes = new ComandoRelay(SalvarAlteracoes, () => TemDocumento && !Ocupado);
            ComandoSugerirNome = new ComandoRelay(SugerirNomePeloPeriodo, () => TemDocumento && !Ocupado);
            ComandoRenomear = new ComandoRelay(Renomear, () => TemDocumento && !Ocupado);
        }

        public DocumentoOfx? Documento
        {
            get => _documento;
            private set
            {
                if (DefinirValor(ref _documento, value))
                {
                    AoMudarPropriedade(nameof(TemDocumento));
                    AoMudarPropriedade(nameof(NomeBanco));
                }
            }
        }

        public bool TemDocumento => Documento is not null;

        public string NomeBanco => Documento?.Banco switch
        {
            Banco.Sicredi => "Sicredi",
            Banco.Santander => "Santander",
            _ => "—"
        };

        public string NomeArquivoEditavel
        {
            get => _nomeArquivoEditavel;
            set => DefinirValor(ref _nomeArquivoEditavel, value);
        }

        public string MensagemStatus
        {
            get => _mensagemStatus;
            set => DefinirValor(ref _mensagemStatus, value);
        }

        public bool Ocupado
        {
            get => _ocupado;
            set => DefinirValor(ref _ocupado, value);
        }

        public ComandoRelay ComandoAbrir { get; }
        public ComandoRelay ComandoSalvarAlteracoes { get; }
        public ComandoRelay ComandoSugerirNome { get; }
        public ComandoRelay ComandoRenomear { get; }

        private void Abrir()
        {
            string? caminho = _seletorArquivo.SelecionarArquivoOfx();
            if (caminho is null)
                return;

            ExecutarComTratamento(() =>
            {
                Documento = _servicoOfx.Abrir(caminho);
                NomeArquivoEditavel = Documento.SugerirNomePorPeriodo();
                MensagemStatus = $"Arquivo carregado: {Documento.NomeArquivo} " +
                                 $"({NomeBanco}) — período {Documento.PeriodoFormatado}.";
            });
        }

        private void SalvarAlteracoes()
        {
            if (Documento is null) return;

            ExecutarComTratamento(() =>
            {
                _servicoOfx.SalvarAlteracoes(Documento);
                MensagemStatus = "Alterações de conta e agência salvas com sucesso.";
            });
        }

        private void SugerirNomePeloPeriodo()
        {
            if (Documento is null) return;
            NomeArquivoEditavel = Documento.SugerirNomePorPeriodo();
            MensagemStatus = $"Nome sugerido a partir do período: {NomeArquivoEditavel}";
        }

        private void Renomear()
        {
            if (Documento is null) return;

            ExecutarComTratamento(() =>
            {
                string novoCaminho = _servicoOfx.Renomear(Documento, NomeArquivoEditavel);
                AoMudarPropriedade(nameof(Documento));
                NomeArquivoEditavel = Documento.NomeArquivo;
                MensagemStatus = $"Arquivo renomeado para: {Path.GetFileName(novoCaminho)}";
            });
        }

        private void ExecutarComTratamento(Action acao)
        {
            try
            {
                Ocupado = true;
                acao();
            }
            catch (Exception ex)
            {
                MensagemStatus = $"Erro: {ex.Message}";
            }
            finally
            {
                Ocupado = false;
            }
        }
    }
}
