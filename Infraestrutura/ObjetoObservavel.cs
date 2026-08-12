using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OFXTools.Infraestrutura
{
    public abstract class ObjetoObservavel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void AoMudarPropriedade([CallerMemberName] string? nomePropriedade = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomePropriedade));
        }
        protected bool DefinirValor<T>(ref T campo, T valor, [CallerMemberName] string? nomePropriedade = null)
        {
            if (EqualityComparer<T>.Default.Equals(campo, valor))
                return false;

            campo = valor;
            AoMudarPropriedade(nomePropriedade);
            return true;
        }
    }
}
