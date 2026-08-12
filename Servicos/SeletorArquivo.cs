using Microsoft.Win32;

namespace OFXTools.Servicos
{
    public class SeletorArquivo : ISeletorArquivo
    {
        public string? SelecionarArquivoOfx()
        {
            var dialogo = new OpenFileDialog
            {
                Title = "Selecione o arquivo OFX",
                Filter = "Arquivos OFX (*.ofx)|*.ofx|Todos os arquivos (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            };

            bool? resultado = dialogo.ShowDialog();
            return resultado == true ? dialogo.FileName : null;
        }
    }
}
