using OFXTools.Modelos;

namespace OFXTools.Servicos.Leitura
{
    public interface ILeitorOfx
    {
        Banco BancoSuportado { get; }
        bool Reconhece(string conteudo);
        DocumentoOfx Ler(string caminhoArquivo, string conteudo);
    }
}
