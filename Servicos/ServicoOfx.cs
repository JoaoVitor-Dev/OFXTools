using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using OFXTools.Modelos;
using OFXTools.Servicos.Leitura;

namespace OFXTools.Servicos
{
    public class ServicoOfx : IServicoOfx
    {
        private readonly FabricaLeitorOfx _fabrica;

        public ServicoOfx(FabricaLeitorOfx? fabrica = null)
        {
            _fabrica = fabrica ?? new FabricaLeitorOfx();
        }

        public DocumentoOfx Abrir(string caminhoArquivo)
        {
            if (!File.Exists(caminhoArquivo))
                throw new FileNotFoundException("Arquivo OFX não encontrado.", caminhoArquivo);

            Encoding codificacao = DetectarCodificacao(caminhoArquivo);
            string conteudo = File.ReadAllText(caminhoArquivo, codificacao);

            ILeitorOfx leitor = _fabrica.ObterLeitor(conteudo);
            return leitor.Ler(caminhoArquivo, conteudo);
        }

        public void SalvarAlteracoes(DocumentoOfx documento)
        {
            if (string.IsNullOrEmpty(documento.ConteudoOriginal))
                throw new InvalidOperationException("Não há conteúdo carregado para salvar.");

            string conteudo = documento.ConteudoOriginal;
            // BRANCHID pode não existir (comum no Sicredi); nesse caso é inserido.
            conteudo = DefinirValorTag(conteudo, "BRANCHID", documento.Agencia, tagAncora: "BANKID");
            conteudo = DefinirValorTag(conteudo, "ACCTID", documento.Conta, tagAncora: "BANKID");

            Encoding codificacao = DetectarCodificacaoPeloCabecalho(documento.Cabecalho);
            File.WriteAllText(documento.CaminhoArquivo, conteudo, codificacao);

            // Mantém em memória o conteúdo já atualizado.
            documento.ConteudoOriginal = conteudo;
        }

        public string Renomear(DocumentoOfx documento, string novoNomeArquivo)
        {
            if (string.IsNullOrWhiteSpace(novoNomeArquivo))
                throw new ArgumentException("O novo nome do arquivo não pode ser vazio.");

            string? pasta = Path.GetDirectoryName(documento.CaminhoArquivo);
            if (string.IsNullOrEmpty(pasta))
                throw new InvalidOperationException("Não foi possível determinar a pasta do arquivo.");

            // Garante a extensão .ofx.
            if (string.IsNullOrEmpty(Path.GetExtension(novoNomeArquivo)))
                novoNomeArquivo += ".ofx";

            string novoCaminho = Path.Combine(pasta, novoNomeArquivo);

            if (!string.Equals(novoCaminho, documento.CaminhoArquivo, StringComparison.OrdinalIgnoreCase))
            {
                if (File.Exists(novoCaminho))
                    throw new IOException($"Já existe um arquivo chamado \"{novoNomeArquivo}\" na pasta.");

                File.Move(documento.CaminhoArquivo, novoCaminho);
                documento.CaminhoArquivo = novoCaminho;
            }

            return novoCaminho;
        }

        private static string DefinirValorTag(string conteudo, string tag, string novoValor, string tagAncora)
        {
            var existente = Regex.Match(conteudo, $"<{tag}>([^<\r\n]*)", RegexOptions.IgnoreCase);
            if (existente.Success)
            {
                // Substitui somente o valor, mantendo a tag de abertura.
                return Regex.Replace(
                    conteudo,
                    $"(<{tag}>)([^<\r\n]*)",
                    m => m.Groups[1].Value + novoValor,
                    RegexOptions.IgnoreCase);
            }

            // Não insere tag vazia.
            if (string.IsNullOrWhiteSpace(novoValor))
                return conteudo;

            // Insere a nova tag após a linha da tag âncora, imitando o estilo do arquivo.
            var ancora = Regex.Match(conteudo, $"<{tagAncora}>[^\r\n]*(\r?\n)", RegexOptions.IgnoreCase);
            if (!ancora.Success)
                return conteudo;

            string quebraLinha = ancora.Groups[1].Value;
            string novaTag = $"<{tag}>{novoValor}</{tag}>{quebraLinha}";
            int posicao = ancora.Index + ancora.Length;

            return conteudo.Insert(posicao, novaTag);
        }

        private static Encoding DetectarCodificacao(string caminhoArquivo)
        {
            // Lê os primeiros bytes como ASCII apenas para inspecionar o cabeçalho.
            string cabecalho;
            using (var leitor = new StreamReader(caminhoArquivo, Encoding.ASCII))
            {
                var buffer = new char[512];
                int lidos = leitor.Read(buffer, 0, buffer.Length);
                cabecalho = new string(buffer, 0, lidos);
            }

            return DetectarCodificacaoPeloCabecalho(cabecalho);
        }

        private static Encoding DetectarCodificacaoPeloCabecalho(string cabecalho)
        {
            string alvo = cabecalho.ToUpperInvariant();

            if (alvo.Contains("CHARSET:UTF-8") || alvo.Contains("ENCODING:UTF-8"))
                return new UTF8Encoding(false);

            // ISO-8859-1 / 1252 -> Latin1 (padrão para a maioria dos bancos BR).
            return Encoding.Latin1;
        }
    }
}
