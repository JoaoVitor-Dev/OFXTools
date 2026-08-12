using System.Diagnostics;
using System.Windows;
using System.Windows.Navigation;
using OFXTools.Servicos;
using OFXTools.ViewModels;

namespace OFXTools.Views
{
    /// <summary>
    /// Janela principal da aplicação. Monta manualmente as dependências
    /// (composição pobre) e define o DataContext com o ViewModel.
    /// </summary>
    public partial class JanelaPrincipal : Window
    {
        public JanelaPrincipal()
        {
            InitializeComponent();

            // Montagem das dependências (poderia ser um contêiner de DI no futuro).
            IServicoOfx servicoOfx = new ServicoOfx();
            ISeletorArquivo seletorArquivo = new SeletorArquivo();

            DataContext = new JanelaPrincipalViewModel(servicoOfx, seletorArquivo);
        }

        /// <summary>
        /// Abre o link do desenvolvedor no navegador padrão do sistema.
        /// </summary>
        private void AoAbrirLink(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }
    }
}
