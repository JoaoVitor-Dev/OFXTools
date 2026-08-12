using System.Windows.Input;

namespace OFXTools.Infraestrutura
{
    public class ComandoRelay : ICommand
    {
        private readonly Action _executar;
        private readonly Func<bool>? _podeExecutar;

        public ComandoRelay(Action executar, Func<bool>? podeExecutar = null)
        {
            _executar = executar ?? throw new ArgumentNullException(nameof(executar));
            _podeExecutar = podeExecutar;
        }

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
        public bool CanExecute(object? parametro) => _podeExecutar?.Invoke() ?? true;
        public void Execute(object? parametro) => _executar();
        public void NotificarPodeExecutarMudou() => CommandManager.InvalidateRequerySuggested();
    }
}
