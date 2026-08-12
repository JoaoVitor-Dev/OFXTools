using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace OFXTools.Infraestrutura
{
    public class ConversorBooleanoParaVisibilidade : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            bool valor = value is bool b && b;

            if (parameter is string texto &&
                texto.Equals("inverso", StringComparison.OrdinalIgnoreCase))
            {
                valor = !valor;
            }

            return valor ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
