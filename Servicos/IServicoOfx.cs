using OFXTools.Modelos;

namespace OFXTools.Servicos
{
    public interface IServicoOfx
    {
        DocumentoOfx Abrir(string caminhoArquivo);
        void SalvarAlteracoes(DocumentoOfx documento);
        string Renomear(DocumentoOfx documento, string novoNomeArquivo);
    }
}
