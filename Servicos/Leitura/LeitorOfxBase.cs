using System.Globalization;
using System.Text.RegularExpressions;
using OFXTools.Modelos;

namespace OFXTools.Servicos.Leitura
{
    public abstract class LeitorOfxBase : ILeitorOfx
    {
        public abstract Banco BancoSuportado { get; }
        protected abstract string[] CodigosBanco { get; }
        protected abstract string[] PalavrasChaveIdentificacao { get; }

        public virtual bool Reconhece(string conteudo)
        {
            if (string.IsNullOrWhiteSpace(conteudo))
                return false;

            // 1) Identificação primária pelo código do banco (BANKID).
            string codigo = ExtrairValorTag(conteudo, "BANKID");
            if (!string.IsNullOrEmpty(codigo) &&
                CodigosBanco.Any(c => c.Equals(codigo, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            // 2) Reforço: procura o nome do banco no conteúdo.
            string alvo = conteudo.ToUpperInvariant();
            return PalavrasChaveIdentificacao.Any(p => alvo.Contains(p.ToUpperInvariant()));
        }

        public virtual DocumentoOfx Ler(string caminhoArquivo, string conteudo)
        {
            var documento = new DocumentoOfx
            {
                CaminhoArquivo = caminhoArquivo,
                ConteudoOriginal = conteudo,
                Banco = BancoSuportado,
                Cabecalho = ExtrairCabecalho(conteudo)
            };

            PreencherDadosConta(documento, conteudo);
            PreencherMovimentacoes(documento, conteudo);
            PreencherPeriodo(documento, conteudo);

            return documento;
        }

        // ----- Passos do Template Method

        protected virtual void PreencherDadosConta(DocumentoOfx documento, string conteudo)
        {
            documento.CodigoBanco = ExtrairValorTag(conteudo, "BANKID");
            documento.Agencia = ExtrairValorTag(conteudo, "BRANCHID");
            documento.Conta = ExtrairValorTag(conteudo, "ACCTID");
            documento.TipoConta = ExtrairValorTag(conteudo, "ACCTTYPE");
        }

        protected virtual void PreencherMovimentacoes(DocumentoOfx documento, string conteudo)
        {
            documento.Movimentacoes.Clear();

            foreach (Match bloco in Regex.Matches(conteudo, "<STMTTRN>(.*?)</STMTTRN>",
                         RegexOptions.Singleline | RegexOptions.IgnoreCase))
            {
                string trecho = bloco.Groups[1].Value;

                var movimentacao = new MovimentacaoOfx
                {
                    Tipo = ExtrairValorTag(trecho, "TRNTYPE"),
                    Identificador = ExtrairValorTag(trecho, "FITID"),
                    Descricao = ExtrairValorTag(trecho, "MEMO"),
                    Data = ConverterData(ExtrairValorTag(trecho, "DTPOSTED")) ?? DateTime.MinValue,
                    Valor = ConverterValor(ExtrairValorTag(trecho, "TRNAMT"))
                };

                documento.Movimentacoes.Add(movimentacao);
            }
        }

        protected virtual void PreencherPeriodo(DocumentoOfx documento, string conteudo)
        {
            var datas = documento.Movimentacoes
                .Where(m => m.Data != DateTime.MinValue)
                .Select(m => m.Data)
                .ToList();

            if (datas.Count > 0)
            {
                documento.DataInicio = datas.Min();
                documento.DataFim = datas.Max();
            }
            else
            {
                documento.DataInicio = ConverterData(ExtrairValorTag(conteudo, "DTSTART"));
                documento.DataFim = ConverterData(ExtrairValorTag(conteudo, "DTEND"));
            }
        }

        protected static string ExtrairValorTag(string conteudo, string tag)
        {
            var correspondencia = Regex.Match(
                conteudo,
                $"<{tag}>([^<\r\n]*)",
                RegexOptions.IgnoreCase);

            return correspondencia.Success ? correspondencia.Groups[1].Value.Trim() : string.Empty;
        }

        protected static DateTime? ConverterData(string valorOfx)
        {
            if (string.IsNullOrWhiteSpace(valorOfx))
                return null;

            // Mantém apenas os dígitos iniciais da data/hora, descartando fuso.
            var somenteData = Regex.Match(valorOfx, @"^\d{8,14}");
            if (!somenteData.Success)
                return null;

            string bruto = somenteData.Value;
            string[] formatos = { "yyyyMMddHHmmss", "yyyyMMddHHmm", "yyyyMMdd" };

            foreach (string formato in formatos)
            {
                if (bruto.Length >= formato.Length &&
                    DateTime.TryParseExact(bruto[..formato.Length], formato,
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime data))
                {
                    return data;
                }
            }

            return null;
        }
        protected static decimal ConverterValor(string valorOfx)
        {
            if (string.IsNullOrWhiteSpace(valorOfx))
                return 0m;

            valorOfx = valorOfx.Replace(",", ".");
            return decimal.TryParse(valorOfx, NumberStyles.Any,
                CultureInfo.InvariantCulture, out decimal valor)
                ? valor
                : 0m;
        }

        protected static string ExtrairCabecalho(string conteudo)
        {
            int indice = conteudo.IndexOf("<OFX>", StringComparison.OrdinalIgnoreCase);
            return indice > 0 ? conteudo[..indice] : string.Empty;
        }
    }
}
